using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class InvershroomController : MonoBehaviour
{
    private MushroomStatus status = MushroomStatus.INITIAL;
    public GameObject ItemSpore;
    private Animator animator;

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private Material origin;
    private Material noSig;
    private Material router;


    // number of sopre that can be generated in each state

    private const int h_limit = 1;
    private int h_num = 0;
    private const int i_limit = 2;
    private int i_num = 0;
    // Start is called before the first frame update
    void Start()
    {
        origin = Resources.Load<Material>("Materials/Spores/Spore of Invershroom");
        noSig = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        router = Resources.Load<Material>("Materials/Spores/Inverse_spore");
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
                DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.INVERSHROOM_SPORE);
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
        } else if (sporeTypeCollision == MushroomStatus.NOURISHMENT) {
            status = MushroomStatus.NOURISHMENT;
        } else if (sporeTypeCollision == MushroomStatus.HYPNOSIS) {
            status = MushroomStatus.HYPNOSIS;
        } else if (sporeTypeCollision == MushroomStatus.INVERSE) {
            status = MushroomStatus.INVERSE;
        }
    }
}
