using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class InvershroomController : MonoBehaviour
{
    private MushroomStatus status = MushroomStatus.INITIAL;
    public GameObject ItemSpore;
    private Animator animator;
    private InputController inputController;

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private Material origin;
    private Material noSig;
    private Material router;

    // Audio components for sound effects
    private AudioSource audioSource;
    private AudioClip hitMushroomSound;
    public AudioClip HintAudio;

    // number of spores that can be generated in each state
    private const int h_limit = 1;
    private int h_num = 0;
    private const int i_limit = 2;
    private int i_num = 0;
    private int count = 0;
    public ParticleSystem particleSystem;

    // Start is called before the first frame update
    void Start()
    {
        origin = Resources.Load<Material>("Materials/Spores/Spore of Invershroom");
        noSig = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        router = Resources.Load<Material>("Materials/Spores/Inverse_spore");
        animator = gameObject.GetComponent<Animator>();
        GameObject player = GameObject.FindWithTag("Player");
        inputController = InputController.GetInstance();
        particleSystem.Stop();

        // Load hit mushroom sound and setup audio source
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        hitMushroomSound = Resources.Load<AudioClip>("Sound Effect/hit-mushroom");
        if (hitMushroomSound == null)
        {
            Debug.LogError("Failed to load hit-mushroom.wav from Resources/Sound Effect folder");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (status == MushroomStatus.HYPNOSIS) {
            animator.SetBool("active", false);
        } else {
            animator.SetBool("active", true);
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "Player" || other.tag == "PlayerBodyPart") {
            Debug.Log("collide");
            if (inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER
                && inputController.GetKey(InputAction.INTERACTION)) 
            {
                audioSource.PlayOneShot(HintAudio);
            }
        }
        
        if(other.CompareTag("projectile")) {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;

            // Play hit mushroom sound effect
            PlayHitMushroomSound();
            Affected();
        }

        
    }
    void OnTriggerStay(Collider other) {
        if (other.tag == "Player" || other.tag == "PlayerBodyPart") {
            if (inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER
                && inputController.GetKey(InputAction.INTERACTION)) 
            {
                audioSource.PlayOneShot(HintAudio);
            }
        }

    }

    // Play hit mushroom sound effect
    void PlayHitMushroomSound()
    {
        if (hitMushroomSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitMushroomSound);
        }
    }


    void Affected() {
        if (sporeTypeCollision == MushroomStatus.INITIAL) {
            if (status == MushroomStatus.INITIAL) {
                DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.INVERSHROOM_SPORE);
                particleSystem.Stop();
            } else if (status == MushroomStatus.HYPNOSIS) {
                if (h_num < h_limit) {
                    DropItem.SetUpDropItem(noSig, gameObject, ItemSpore, IngredientType.NO_SIGNAL);
                    h_num += 1;
                }
            } else if (status == MushroomStatus.INVERSE) {
                if (i_num < i_limit) {
                    DropItem.SetUpDropItem(router, gameObject, ItemSpore, IngredientType.ROUTER);
                    i_num += 1;
                }      
            }
            count += 1;
            if (status != MushroomStatus.INITIAL && count >= 2) {
                status = MushroomStatus.INITIAL;
                particleSystem.Stop();
                count = 0;
            }
        } else if (sporeTypeCollision == MushroomStatus.NOURISHMENT) {
            status = MushroomStatus.NOURISHMENT;
            ChangeParticleColor(Color.green);
            particleSystem.Play();
        } else if (sporeTypeCollision == MushroomStatus.HYPNOSIS) {
            status = MushroomStatus.HYPNOSIS;
            ChangeParticleColor(Color.blue);
            particleSystem.Play();
        } else if (sporeTypeCollision == MushroomStatus.INVERSE) {
            status = MushroomStatus.INVERSE;
            ChangeParticleColor(Color.white);   
            particleSystem.Play();
        }
    }
    void ChangeParticleColor(Color color)
    {
        var mainModule = particleSystem.main;
        
        mainModule.startColor = color;
    }
}

