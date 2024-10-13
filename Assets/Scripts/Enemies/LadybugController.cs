using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class LadybugController : MonoBehaviour
{
    private GameObject player;
    private Controller c;

    private Animator animator;

    private float speed = 2.0f;

    public float safeDistance = 3.0f; // ladybug run away from player when within this distance 

    public bool runningAway = false;

    public float rotationSpeed = 5.0f;
    private float atk = 0.5f;
    private Vector3 bigger = new Vector3(0.6f, 0.6f, 0.6f);  
    private Vector3 normal = new Vector3(0.4f, 0.4f, 0.4f); 

    public GameObject ItemSpore;

    private Material origin;
    private Material fd;
    private Material stronger;
    private Material herbicide;

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private MushroomStatus status = MushroomStatus.INITIAL;
    private int count = 0;

    private const int o_limit = 1;
    private int o_num = 0;
    private const int n_limit = 2;
    private int n_num = 0;
    private const int i_limit = 3;
    private int i_num = 0;

    private AudioSource audioSource; 
    private AudioClip fastCrawlingSound; 
    private AudioClip hitMushroomSound; 
    public ParticleSystem particleSystem;

    void Start() {
        animator = gameObject.GetComponent<Animator>();
        origin = Resources.Load<Material>("Materials/Spores/Spore of Ladybug Mushroom");
        fd = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        stronger = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        herbicide = Resources.Load<Material>("Materials/Spores/Inverse_spore");
        player = GameObject.FindWithTag("Player");
        c = player.GetComponent<Controller>();
        particleSystem.Stop();

        
        audioSource = GetComponent<AudioSource>(); 
        if (audioSource == null) {
            audioSource = gameObject.AddComponent<AudioSource>(); 
        }

      
        fastCrawlingSound = Resources.Load<AudioClip>("Sound Effect/fast-crawling");
        if (fastCrawlingSound == null) {
            Debug.LogError("Failed to load fast-crawling.wav from Resources/Sound Effect folder");
        }

        
        hitMushroomSound = Resources.Load<AudioClip>("Sound Effect/hit-mushroom");
        if (hitMushroomSound == null) {
            Debug.LogError("Failed to load hit-mushroom.wav from Resources/Sound Effect folder");
        }
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance < safeDistance)
        {
            RunAway();
        }
        else
        {
            runningAway = false;
            if (animator != null)
            {
                animator.SetBool("moving", false);
            }

            // stop csrawling sound
            StopCrawlingSound();
        }

        
        if (status == MushroomStatus.NOURISHMENT) {
            transform.localScale = Vector3.Lerp(transform.localScale, bigger, speed * Time.deltaTime);
        }else {
            transform.localScale = Vector3.Lerp(transform.localScale, normal, speed * Time.deltaTime);
        }
    }

    void RunAway()
    {
        if (!runningAway)
        {
            runningAway = true;
            if (animator != null)
            {
                animator.SetBool("moving", true);
            }

            // play crawling sound
            PlayCrawlingSound();
        }

        Vector3 directionAwayFromPlayer = (transform.position - player.transform.position).normalized;
        directionAwayFromPlayer.y = 0;
        Quaternion lookRotation = Quaternion.LookRotation(directionAwayFromPlayer);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);

        // Move the enemy in the opposite direction of the player
        transform.position += directionAwayFromPlayer * (speed * 2) * Time.deltaTime;
    }

    // play crawling sound
    void PlayCrawlingSound()
    {
        if (fastCrawlingSound != null && audioSource != null && !audioSource.isPlaying)
        {
            audioSource.clip = fastCrawlingSound;
            audioSource.loop = true; 
            audioSource.Play();
        }
    }


    void StopCrawlingSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }


    void OnTriggerEnter(Collider other) {

        if (other.tag == "Player" || other.tag == "PlayerBodyPart") {
            c.UpdateHP(c.HP-atk);
        }
        if(other.CompareTag("projectile")) {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
            
            // play hit sound
            PlayHitMushroomSound();
            Affected();
        }

        
    }

    // play hitsound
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
                    DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.LADYBUG_SPORE);
                    o_num += 1;
                }
                particleSystem.Stop();
            } else if (status == MushroomStatus.NOURISHMENT) {
                if (n_num < n_limit) {
                    DropItem.SetUpDropItem(stronger, gameObject, ItemSpore, IngredientType.STRONGER);
                    n_num += 1;
                }
            } else if (status == MushroomStatus.INVERSE) {
                if (i_num < i_limit) {
                    DropItem.SetUpDropItem(herbicide, gameObject, ItemSpore, IngredientType.HERBICIDE);
                    i_num += 1;
                }        
            }
            count += 1;
            if (status != MushroomStatus.INITIAL && count >= 2) {
                status = MushroomStatus.INITIAL;
                count = 0;
                particleSystem.Stop();
            }
        } else if (sporeTypeCollision == MushroomStatus.NOURISHMENT) {
            status = MushroomStatus.NOURISHMENT;
            speed = speed * 2;
            ChangeParticleColor(Color.green);
            particleSystem.Play();
        } else if (sporeTypeCollision == MushroomStatus.HYPNOSIS) {
            status = MushroomStatus.HYPNOSIS;
            speed = 0;
            ChangeParticleColor(Color.blue);
            particleSystem.Play();
        } else if (sporeTypeCollision == MushroomStatus.INVERSE) {
            status = MushroomStatus.INVERSE;
            speed = speed / 2;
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
