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
    public MushroomStatus sporeType = MushroomStatus.INITIAL; 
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

    private AudioSource audioSource;  
    private AudioClip walkingSound;
    private AudioClip sporeShootingSound;
    private AudioSource sporeAudioSource;

    private InputController inputController;

    public UnityEvent changeSporeEvent;
    public UnityEvent changePotionEvent;
    public UnityEvent shootEvent;

    void Start()
    {

        animator = player.GetComponent<Animator>();
        objRenderer = playerInside.GetComponent<SkinnedMeshRenderer>();
        nourishment = Resources.Load<Material>("Materials/Player/nourishment");
        origin = Resources.Load<Material>("Materials/Player/player");
        hyponosis = Resources.Load<Material>("Materials/Player/Hyponosis");
        inverse = Resources.Load<Material>("Materials/Player/inverse");

        // add audio 
        audioSource = player.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = player.AddComponent<AudioSource>();
        }

        // load floor-walking sound
        walkingSound = Resources.Load<AudioClip>("Sound Effect/floor-walking");
        if (walkingSound == null)
        {
            Debug.LogError("Failed to load floor-walking.wav from Resources/Sound Effect folder");
        }

        // add new audio source for spore-shooting
        sporeAudioSource = gameObject.AddComponent<AudioSource>();

        // Load spore-shooting sound
        sporeShootingSound = Resources.Load<AudioClip>("Sound Effect/spore-shooting");
        if (sporeShootingSound == null)
        {
            Debug.LogError("Failed to load spore-shooting.wav from Resources/Sound Effect folder");
        }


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
        
        if (inputController.GetKeyDown(InputAction.FIRE))
        {
            SpawnSpore();
            shootEvent.Invoke();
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

     // play walking audio clip
    void PlayWalkingSound()
    {
        if (walkingSound != null && audioSource != null)
        {
            audioSource.clip = walkingSound;
            audioSource.volume = 4f;
            audioSource.pitch = 0.8f;
            audioSource.Play();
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
        // Make the player invulnerable
        isInvulnerable = true;

        // Wait for the invulnerable time to pass
        yield return new WaitForSeconds(invulnerableTime);

        // Make the player vulnerable again
        isInvulnerable = false;
    }

}
