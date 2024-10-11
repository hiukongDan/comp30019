using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;
using UnityEngine.Events;

public class Controller : MonoBehaviour
{
    // private float walkspeed = 1;
    public float turnSpeed = 300;
    public float verticalInput;
    public float horizontalInput;
    public GameObject spore;
    public MushroomStatus sporeType {get; private set;}
    public Transform sporeSpawnPoint;
    public float sporeSpeed;
    private Vector3 currentPosition;

    public float HP = 3;
    public float invulnerableTime = 1.5f;
    public bool isInvulnerable = false;

    public GameObject player;
    public GameObject playerInside;
    private Animator animator;
    private SkinnedMeshRenderer objRenderer;

    private Material nourishment;
    private Material origin;
    private Material hyponosis;
    private Material inverse;

    public AudioSource audioSource { get; private set; }
    public AudioSource sporeAudioSource { get; private set; }
    public AudioClip deathSound;
    public AudioClip injurySound; 
    private AudioClip walkingSound;
    private AudioClip sporeShootingSound;
    private AudioSource deathAudioSource;
    private AudioSource healthAudioSource;

    private InputController inputController;

    private AudioSource dialogAudioSource;
    public AudioClip level1Dialog2;
    public AudioClip level1Dialog3;
    private bool dialog1Finished = false;
    private bool dialog2Played = false;
    private bool dialog3Played = false;

    public UnityEvent changeSporeEvent;
    public UnityEvent changePotionEvent;
    public UnityEvent shootEvent;
    public UnityEvent hpChangeEvent;
    public UnityEvent playerDieEvent;
    public UnityEvent openInventoryEvent;

    private float playWalkSoundTimestamp = 0;
    [Tooltip("In seconds")]
    public float playWalkSoundInterval = 1f;

    public Material damageSwapMat;
    [Tooltip("In seconds")]
    public float damageSwapDuration=0.1f;

    void Start()
    {

        animator = player.GetComponent<Animator>();
        objRenderer = playerInside.GetComponent<SkinnedMeshRenderer>();
        nourishment = Resources.Load<Material>("Materials/Player/nourishment");
        origin = Resources.Load<Material>("Materials/Player/player");
        hyponosis = Resources.Load<Material>("Materials/Player/Hyponosis");
        inverse = Resources.Load<Material>("Materials/Player/inverse");

        sporeType = MushroomStatus.INITIAL;

        // add and load floor-walking sound
        audioSource = player.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = player.AddComponent<AudioSource>();
        }

        walkingSound = Resources.Load<AudioClip>("Sound Effect/floor-walking");
        if (walkingSound == null)
        {
            Debug.LogError("Failed to load floor-walking.wav from Resources/Sound Effect folder");
        }

        // add and load spore-shooting sound
        sporeAudioSource = gameObject.AddComponent<AudioSource>();

        sporeShootingSound = Resources.Load<AudioClip>("Sound Effect/spore-shooting");
        if (sporeShootingSound == null)
        {
            Debug.LogError("Failed to load spore-shooting.wav from Resources/Sound Effect folder");
        }

        // add and load dialog audio source
        dialogAudioSource = gameObject.AddComponent<AudioSource>();
        level1Dialog2 = Resources.Load<AudioClip>("Sound Effect/level1-2move");
        level1Dialog3 = Resources.Load<AudioClip>("Sound Effect/level1-3shoot");

        // add and load death audio source
        deathAudioSource = gameObject.AddComponent<AudioSource>();
        deathSound = Resources.Load<AudioClip>("Sound Effect/death");

        // add and load injury audio source
        healthAudioSource = gameObject.AddComponent<AudioSource>();
        injurySound = Resources.Load<AudioClip>("Sound Effect/injury");

        inputController = InputController.GetInstance();
    }


    // Update is called once per frame
    void Update()
    {

        bool isAnyKeyPressed = inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER 
                        && (inputController.GetAxis(InputAxis.Horizontal) != 0 
                            || inputController.GetAxis(InputAxis.Vertical) != 0);


        if (animator != null)
        {
            animator.SetBool("is_walking", isAnyKeyPressed);
        }

        // play or stop walking audio clip
        if (isAnyKeyPressed && !audioSource.isPlaying)
        {
            PlayWalkingSound();
        }
        else if (!isAnyKeyPressed && audioSource.isPlaying)
        {
            StopWalkingSound();
        }

        // logic for play dialog
        HandleNarration();

        if (inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER)
        {
            if (inputController.GetKeyDown(InputAction.CHANGE_SPORE_LEFT))
            {
                sporeType = (MushroomStatus)(((int)sporeType - 1 + (int)MushroomStatus.TOTAL) % (int)MushroomStatus.TOTAL);
                changeCharacterMaterial(sporeType);
                changeSporeEvent.Invoke();
            } else if(inputController.GetKeyDown(InputAction.CHANGE_SPORE_RIGHT))
            {
                sporeType = (MushroomStatus)(((int)sporeType + 1) % (int)MushroomStatus.TOTAL);
                changeCharacterMaterial(sporeType);
                changeSporeEvent.Invoke();
            } 
            else if (inputController.GetKeyDown(InputAction.FIRE))
            {
                if (dialog1Finished) 
                {
                    SpawnSpore();
                    shootEvent.Invoke();
                    PlayDialog2(); 
                }
            }
            else if (isAnyKeyPressed && dialog1Finished && !dialog3Played) 
            {
                if (dialog2Played && !dialogAudioSource.isPlaying) 
                {
                    PlayDialog3(); 
                }
            }
            
            if (inputController.GetKeyDown(InputAction.OPEN_INVENTORY))
            {
                openInventoryEvent.Invoke();
            }
        }
    }

    private void changeCharacterMaterial(MushroomStatus sporeType)
    {
        switch(sporeType)
        {
            case MushroomStatus.INITIAL:
                ChangeMaterial(origin);
                break;
            case MushroomStatus.NOURISHMENT:
                ChangeMaterial(nourishment);
                break;
            case MushroomStatus.HYPNOSIS:
                ChangeMaterial(hyponosis);
                break;
            case MushroomStatus.INVERSE:
                ChangeMaterial(inverse);
                break;
            default:
                break;
        }
    }

    // logic for playing dialog clips
    void HandleNarration()
    {
        if (!dialog1Finished)
        {
            if (!AudioManager.Instance.dialogSource.isPlaying)
            {
                dialog1Finished = true; 
            }
        }
    }

    // play dialog2 when player shoot
    void PlayDialog2()
    {
        if (dialog1Finished && level1Dialog2 != null && !dialog2Played && !dialogAudioSource.isPlaying)
        {
            dialogAudioSource.clip = level1Dialog2;
            dialogAudioSource.Play();
            dialog2Played = true;
        }
    }

    // play dialog3 when player move
    void PlayDialog3()
    {
        if (dialog1Finished && dialog2Played && !dialogAudioSource.isPlaying && level1Dialog3 != null && !dialog3Played)
        {
            dialogAudioSource.clip = level1Dialog3;
            dialogAudioSource.Play();
            dialog3Played = true;
        }
    }

     // play walking audio clip
    void PlayWalkingSound()
    {
        if (walkingSound != null && audioSource != null && playWalkSoundTimestamp + playWalkSoundInterval < Time.time)
        {
            audioSource.clip = walkingSound;
            audioSource.pitch = 0.8f;
            audioSource.Play();

            playWalkSoundTimestamp = Time.time;
        }
    }

    // stop walking audio clip
    void StopWalkingSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    // logic of spore-shooting
    void SpawnSpore() 
    {
        GameObject go = Instantiate(spore);
        go.SetActive(false);
        go.tag = "projectile";
        go.transform.position = sporeSpawnPoint.position;
        
        MovingForward mf = go.GetComponent<MovingForward>();
        mf.speed = sporeSpeed;
        mf.direction = transform.forward;
        mf.SporeType = sporeType;
        
        MeshRenderer sporeRenderer = go.GetComponent<MeshRenderer>();
        Material mat = null; 
        
        if(sporeType == MushroomStatus.INITIAL){
            mat = Resources.Load<Material>("Materials/Spores/Catalysis");
        }else if(sporeType == MushroomStatus.NOURISHMENT) {
            mat = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        }else if(sporeType == MushroomStatus.HYPNOSIS) {
            mat = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        }else if (sporeType == MushroomStatus.INVERSE) {
            mat = Resources.Load<Material>("Materials/Spores/Inverse_spore");
        }
        if (mat != null)
        {
            sporeRenderer.material = mat;
        }

        // play spore-shooting sound
        PlaySporeShootingSound();
            
        go.SetActive(true);
    }


    void PlaySporeShootingSound()
    {
        if (sporeShootingSound != null && sporeAudioSource != null)
        {
            sporeAudioSource.PlayOneShot(sporeShootingSound);  // play once
        }
    }

    public void UpdateHP(float newHP)
    {
        if (newHP < HP) 
        {
            PlayInjurySound();
        }
        if (HP > newHP)
        {
            StartCoroutine(Invulnerable());
        }
        HP = newHP;
        hpChangeEvent.Invoke();
        if (HP <= 0)
        {
            playerDieEvent.Invoke();
            PlayDeathSound(); 
        }
    }

    // play death sound
    void PlayDeathSound()
    {
        if (deathSound != null && deathAudioSource != null)
        {
            deathAudioSource.PlayOneShot(deathSound);  
        }
    }

    // play injury sound
    void PlayInjurySound()
    {
        if (injurySound != null && healthAudioSource != null)
        {
            healthAudioSource.PlayOneShot(injurySound);  
        }
    }


    
    private void OnDrawGizmos()
    {
        // spawn offset
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(sporeSpawnPoint.position, 0.1f);
    }


    void ChangeMaterial(Material m)
    {
        objRenderer.material = m;
    }

    public IEnumerator Invulnerable()
    {

        isInvulnerable = true;
        float timestamp = Time.time;
        int swapTimes = Mathf.CeilToInt(invulnerableTime / damageSwapDuration / 2);
        SkinnedMeshRenderer mr = transform.Find("player/player").GetComponent<SkinnedMeshRenderer>();
        Material matOri = mr.material;
        WaitForSeconds waitForSeconds = new WaitForSeconds(damageSwapDuration);
        bool hasSetInvulnerable = false;
        // swap mats
        for (int i = 0; i < swapTimes; i++)
        {
            mr.material = damageSwapMat;
            // check time
            if (!hasSetInvulnerable && timestamp + invulnerableTime < Time.time) { isInvulnerable = false; hasSetInvulnerable = true; }
            yield return waitForSeconds;
            mr.material = matOri;
            yield return waitForSeconds;
            // check time
            if (!hasSetInvulnerable && timestamp + invulnerableTime < Time.time) { isInvulnerable = false; hasSetInvulnerable = true; }
        }

        if (!hasSetInvulnerable)
        {
            isInvulnerable = false;
        }
    }

}
