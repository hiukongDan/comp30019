using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class HornshroomController : MonoBehaviour
{
    public int age = 1; // 1 for young, 2 for old
    private MushroomStatus status = MushroomStatus.INITIAL;
    public GameObject ItemSpore;
    private Animator animator;
    private Controller c;
    public float atk = 1;

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private Material origin;
    private Material ps;
    private Material wisdom;
    private Material debris;

    public GameObject replacement;

    // Audio components for sound effects
    private AudioSource audioSource;  
    private AudioClip hitMushroomSound; 

    // number of spores that can be generated in each state
    private const int o_limit = 3;
    private int o_num = 0;
    private const int h_limit = 1;
    private int h_num = 0;
    private const int n_limit = 5;
    private int n_num = 0;
    private const int i_limit = 2;
    private int i_num = 0;
  
    private  int count = 0;
    public ParticleSystem particleSystem;

    void Start()
    {
        origin = Resources.Load<Material>("Materials/Spores/Spore of Hornshroom");
        ps = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        wisdom = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        debris = Resources.Load<Material>("Materials/Spores/Inverse_spore");
        animator = gameObject.GetComponent<Animator>();
        GameObject player = GameObject.FindWithTag("Player");
        c = player.GetComponent<Controller>();
        particleSystem.Stop();

        // Load hit mushroom sound and audio source setup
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
            c.UpdateHP(c.HP-atk);
        }
        
        if(other.CompareTag("projectile")) {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
            
            // Play hit mushroom sound effect
            PlayHitMushroomSound();
            Affected();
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
                if (o_num < o_limit) {
                    DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.HORNSHROOM_SPORE);
                    o_num += 1;
                }
                particleSystem.Stop();
            } else if (status == MushroomStatus.HYPNOSIS) {
                if (h_num < h_limit) {
                    DropItem.SetUpDropItem(ps, gameObject, ItemSpore, IngredientType.PEACEFUL_SLEEP);
                    h_num += 1;
                }
            } else if (status == MushroomStatus.NOURISHMENT) {
                if (n_num < n_limit) {
                    DropItem.SetUpDropItem(wisdom, gameObject, ItemSpore, IngredientType.WISDOM);
                    n_num += 1;
                } 
            } else if (status == MushroomStatus.INVERSE) {
                if (i_num < i_limit) {
                    DropItem.SetUpDropItem(debris, gameObject, ItemSpore, IngredientType.DEBRIS);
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
            gameObject.SetActive(false);
            replacement.SetActive(true);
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

