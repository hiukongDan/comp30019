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

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private Material origin;
    private Material ps;
    private Material wisdom;
    private Material debris;

    public GameObject replacement;


    // number of sopre that can be generated in each state
    private const int o_limit = 3;
    private int o_num = 0;
    private const int h_limit = 1;
    private int h_num = 0;
    private const int n_limit = 5;
    private int n_num = 0;
    private const int i_limit = 2;
    private int i_num = 0;
  

    void Start()
    {
        origin = Resources.Load<Material>("Materials/Spores/Spore of Hornshroom");
        ps = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        wisdom = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        debris = Resources.Load<Material>("Materials/Spores/Inverse_spore");
        animator = gameObject.GetComponent<Animator>();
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
        
        if(other.CompareTag("projectile")) {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
            // play hit mushroom sound 
            SoundManager.Instance.PlayHitMushroomSound();
        }

        if (sporeTypeCollision == MushroomStatus.INITIAL) {
            if (status == MushroomStatus.INITIAL) {
                if (o_num < o_limit) {
                    DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.HORNSHROOM_SPORE);
                    o_num += 1;
                }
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
        } else if (sporeTypeCollision == MushroomStatus.NOURISHMENT) {
            status = MushroomStatus.NOURISHMENT;
        } else if (sporeTypeCollision == MushroomStatus.HYPNOSIS) {
            status = MushroomStatus.HYPNOSIS;
        } else if (sporeTypeCollision == MushroomStatus.INVERSE) {
            status = MushroomStatus.INVERSE;
            gameObject.SetActive(false);
            replacement.SetActive(true);
        }
    }
}
