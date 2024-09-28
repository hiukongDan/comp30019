using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class CerebralController : MonoBehaviour
{
    private MushroomStatus status = MushroomStatus.INITIAL;
    public GameObject ItemSpore;
    private Animator animator;
    private Controller c;
    private float atk = 1.0f;

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private Material origin;
    private Material fn;
    private Material hunter;

    private AudioSource audioSource; 
    private AudioClip hitMushroomSound; 

    // number of sopre that can be generated in each state
    private const int o_limit = 2;
    private int o_num = 0;
    private const int h_limit = 1;
    private int h_num = 0;
    private const int n_limit = 4;
    private int n_num = 0;

    // Start is called before the first frame update
    void Start()
    {
        origin = Resources.Load<Material>("Materials/Spores/Spore of Cerebral Research Fungus");
        fn = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        hunter = Resources.Load<Material>("Materials/Spores/Nourishment_spore");

        animator = gameObject.GetComponent<Animator>();
        GameObject player = GameObject.FindWithTag("Player");
        Transform parentTransform = player.transform.parent;
        if (parentTransform != null)
        {
            GameObject playerParent = parentTransform.gameObject;
            c = playerParent.GetComponent<Controller>();

        }
    
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        
        hitMushroomSound = Resources.Load<AudioClip>("Sound Effect/hit-mushroom");
        if (hitMushroomSound == null) {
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

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" || other.tag == "PlayerBodyPart") {
            if (c.isInvulnerable == false) {
                c.HP = c.HP - atk;
                StartCoroutine(c.Invulnerable());
            }else {
                return;
            }    
        }
        if (other.CompareTag("projectile"))
        {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
            //play hit sound
            PlayHitMushroomSound();
        }

        if (sporeTypeCollision == MushroomStatus.INITIAL)
        {
            if (status == MushroomStatus.INITIAL)
            {
                if (o_num < o_limit)
                {
                    DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.CEREBRAL_SPORE);
                    o_num += 1;
                }
            }
            else if (status == MushroomStatus.HYPNOSIS)
            {
                if (h_num < h_limit)
                {
                    DropItem.SetUpDropItem(fn, gameObject, ItemSpore, IngredientType.FRAUDSTERS_NEGLIGENCE);
                    h_num += 1;
                }
            }
            else if (status == MushroomStatus.NOURISHMENT)
            {
                if (n_num < n_limit)
                {
                    DropItem.SetUpDropItem(hunter, gameObject, ItemSpore, IngredientType.HUNTER);
                    n_num += 1;
                }
            }
        }
        else if (sporeTypeCollision == MushroomStatus.NOURISHMENT)
        {
            status = MushroomStatus.NOURISHMENT;
        }
        else if (sporeTypeCollision == MushroomStatus.HYPNOSIS)
        {
            status = MushroomStatus.HYPNOSIS;
        }
        else if (sporeTypeCollision == MushroomStatus.INVERSE)
        {
            status = MushroomStatus.INVERSE;
        }
    }

    // play hit sound
    void PlayHitMushroomSound()
    {
        if (hitMushroomSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitMushroomSound);  
        }
    }

    void OnTriggerStay(Collider other) {
        if (other.tag == "Player" || other.tag == "PlayerBodyPart") {
            if (c.isInvulnerable == false) {
                c.HP = c.HP - atk;
                StartCoroutine(c.Invulnerable());
            }else {
                return;
            }    
        }
    }
}
