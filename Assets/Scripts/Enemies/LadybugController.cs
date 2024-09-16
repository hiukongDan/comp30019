using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class LadybugController : MonoBehaviour
{
    public GameObject player;

    public Animator animator;

    private float speed = 2.0f;

    public float safeDistance = 3.0f; // ladybug run away from player when within this distance 

    public bool runningAway = false;

    public float rotationSpeed = 5.0f;

    public GameObject ItemSpore;

    private Material origin;
    private Material fd;
    private Material stronger;
    private Material herbicide;

    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;

    private MushroomStatus status = MushroomStatus.INITIAL;

    void Start() {
        animator = gameObject.GetComponent<Animator>();
        origin = Resources.Load<Material>("Materials/Spores/Spore of Ladybug Mushroom");
        fd = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        stronger = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        herbicide = Resources.Load<Material>("Materials/Spores/Inverse_spore");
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
        }

        Vector3 directionAwayFromPlayer = (transform.position - player.transform.position).normalized;
        directionAwayFromPlayer.y = 0;
        Quaternion lookRotation = Quaternion.LookRotation(directionAwayFromPlayer);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);

        // Move the enemy in the opposite direction of the player
        transform.position += directionAwayFromPlayer * (speed * 2) * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other) {
        if(other.CompareTag("projectile")) {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
        }

        if (sporeTypeCollision == MushroomStatus.INITIAL) {
            if (status == MushroomStatus.INITIAL) {
                DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.LADYBUG_SPORE);
            } else if (status == MushroomStatus.NOURISHMENT) {
                DropItem.SetUpDropItem(stronger, gameObject, ItemSpore, IngredientType.STRONGER);
            } else if (status == MushroomStatus.HYPNOSIS) {
                DropItem.SetUpDropItem(fd, gameObject, ItemSpore, IngredientType.FEIGN_DEATH);
            } else if (status == MushroomStatus.INVERSE) {
                DropItem.SetUpDropItem(herbicide, gameObject, ItemSpore, IngredientType.HERBICIDE);
            }
        } else if (sporeTypeCollision == MushroomStatus.NOURISHMENT) {
            status = MushroomStatus.NOURISHMENT;
            speed = speed * 2;
        } else if (sporeTypeCollision == MushroomStatus.HYPNOSIS) {
            status = MushroomStatus.HYPNOSIS;
            speed = 0;
        } else if (sporeTypeCollision == MushroomStatus.INVERSE) {
            status = MushroomStatus.INVERSE;
            speed = speed / 2;
        }
    }
}
