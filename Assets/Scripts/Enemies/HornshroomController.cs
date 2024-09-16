using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class HornshroomController : MonoBehaviour
{
    public int age = 1; // 1 for young, 2 for old
    private MushroomStatus status = MushroomStatus.INITIAL;
    public GameObject ItemSpore;

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private Material origin;
    private Material ps;
    private Material wisdom;
    private Material debris;

    public GameObject replacement;
  

    void Start()
    {
        origin = Resources.Load<Material>("Materials/Spores/Spore of Hornshroom");
        ps = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        wisdom = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        debris = Resources.Load<Material>("Materials/Spores/Inverse_spore");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        if(other.CompareTag("projectile")) {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
        }

        if (sporeTypeCollision == MushroomStatus.INITIAL) {
            if (status == MushroomStatus.INITIAL) {
                DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.HORNSHROOM_SPORE);
            } else if (status == MushroomStatus.NOURISHMENT) {
                DropItem.SetUpDropItem(wisdom, gameObject, ItemSpore, IngredientType.WISDOM);
            } else if (status == MushroomStatus.HYPNOSIS) {
                DropItem.SetUpDropItem(ps, gameObject, ItemSpore, IngredientType.PEACEFUL_SLEEP);
            } else if (status == MushroomStatus.INVERSE) {
                DropItem.SetUpDropItem(debris, gameObject, ItemSpore, IngredientType.DEBRIS);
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
