using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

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

        audioSource.loop = true;  // walking sound loop playback 

        inputController = InputController.GetInstance();
    }


    // Update is called once per frame
    void Update()
    {
        // Debug.Log("HP: "+HP);
        //verticalInput = Input.GetAxis("Vertical");
        //horizontalInput = Input.GetAxis("Horizontal");
        

        // move the plane forward at a constant rate
        //transform.Translate(Vector3.forward* walkspeed  * horizontalInput);

        // tilt the plane up/down based on up/down arrow keys
        //transform.Translate(Vector3.right  * walkspeed * -verticalInput);
    

        //bool isAnyKeyPressed = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || 
        //                       Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) ||
        //                       Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) ||
        //                       Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);

        bool isAnyKeyPressed = inputController.GetAxis(InputAxis.Horizontal) != 0 ||
                          inputController.GetAxis(InputAxis.Vertical) != 0;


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

        // change material when change spore type
        //if (Input.GetKeyDown(KeyCode.Keypad2) || Input.GetKey(KeyCode.Alpha2))
        //{   
        //    ChangeMaterial(nourishment);
        //    sporeType = MushroomStatus.NOURISHMENT;
        //}
        //if (Input.GetKey(KeyCode.Keypad1) || Input.GetKey(KeyCode.Alpha1)) 
        //{
        //    ChangeMaterial(origin);
        //    sporeType = MushroomStatus.INITIAL;
        //}
        //if (Input.GetKey(KeyCode.Keypad3) || Input.GetKey(KeyCode.Alpha3)) 
        //{
        //    ChangeMaterial(hyponosis);
        //    sporeType = MushroomStatus.HYPNOSIS;
        //}
        //if (Input.GetKey(KeyCode.Keypad4) || Input.GetKey(KeyCode.Alpha4)) 
        //{
        //    ChangeMaterial(inverse);
        //    sporeType = MushroomStatus.INVERSE;
        //}

        if (inputController.GetKeyDown(InputAction.CHANGE_SPORE_LEFT))
        {
            sporeType = (MushroomStatus)(((int)sporeType - 1 + (int)MushroomStatus.TOTAL) % (int)MushroomStatus.TOTAL);
            changeCharacterMaterial(sporeType);
        } else if(inputController.GetKeyDown(InputAction.CHANGE_SPORE_RIGHT))
        {
            sporeType = (MushroomStatus)(((int)sporeType + 1) % (int)MushroomStatus.TOTAL);
            changeCharacterMaterial(sporeType);
        }
        
        if (inputController.GetKeyDown(InputAction.FIRE))
        {
            SpawnSpore();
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
