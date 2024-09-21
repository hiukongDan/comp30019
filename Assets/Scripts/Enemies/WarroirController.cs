using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;
using UnityEngine.AI;

public class WarroirController : MonoBehaviour
{   
    // component here
    private GameObject player;
    private Animator animator;
    private GameObject playerParent;
    


    // mushroom data here
    public float speed = 0.1f;
    public float atk = 1.5f;
    public float trackingDistance = 10.0f;
    private float attackDistance = 1.1f;
    private bool isAttacking = false;
    private bool isMoving = false;
    public Vector3 directionOffset = new Vector3(-1f, 0, -1f);
    public float rotationSpeed = 4.0f;



    public GameObject ItemSpore;
    public MushroomStatus status = MushroomStatus.INITIAL;
    private Material origin;
    private Material tardiness;
    private Material anger;
    private Material deserter;
    private const int o_limit = 3;
    private int o_num = 0;
    private const int h_limit = 1;
    private int h_num = 0;
    private const int n_limit = 5;
    private int n_num = 0;
    private const int i_limit = 3;
    private int i_num = 0;

    
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        
        player = GameObject.FindWithTag("Player");

        Transform parentTransform = player.transform.parent;

        if (parentTransform != null)
        {
            playerParent = parentTransform.gameObject;
        }
        origin = Resources.Load<Material>("Materials/Spores/Spore of Warrior Mushroom");
        tardiness = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        anger = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        deserter = Resources.Load<Material>("Materials/Spores/Inverse_spore");
    }

    // Update is called once per frame
    void Update()
    {   
        
        float distance = Vector3.Distance(gameObject.transform.position, player.transform.position);
        if (distance <= (trackingDistance + attackDistance) && distance > attackDistance) {
            isAttacking = false;
            animator.SetBool("isAttacking", false);
            moving();
        } else if (distance <= attackDistance) {
            isMoving = false;
            animator.SetBool("isMoving", false);
            attacking();
        }
        Debug.Log("isMoving:"+isMoving);
        Debug.Log("isAttacking"+isAttacking);
    }

    void moving() {
        if (!isMoving) {
            isMoving = true;
            if (animator != null){
                animator.SetBool("isMoving", true);
            }
        }
        Vector3 direction = (player.transform.position - transform.position).normalized;
        direction.y = 0;
        
        direction = direction + directionOffset;
        direction = direction.normalized;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        // Vector3 direction = (player.transform.position - transform.position).normalized;
        // direction.y = 0;
        // Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        // rb.MovePosition(transform.position + direction * speed * Time.fixedDeltaTime);

        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
    }

    void attacking() {
        if (!isAttacking) {
            isAttacking = true;
            if (animator != null){
                animator.SetBool("isAttacking", true);
            }
        }
        Vector3 direction = (player.transform.position - transform.position).normalized;
        direction.y = 0;
        direction = direction + directionOffset + directionOffset + directionOffset;
        direction = direction.normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "Player") {
            Controller c = playerParent.GetComponent<Controller>();
            c.HP = c.HP - atk;
        }
        if (other.tag == "projectile") {
            MushroomStatus sporeType = other.gameObject.GetComponent<MovingForward>().SporeType;
            if (sporeType == MushroomStatus.INITIAL) {
                if (status == MushroomStatus.INITIAL) {
                    if (o_num < o_limit) {
                        DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.HORNSHROOM_SPORE);
                        o_num += 1;
                    }
                } else if (status == MushroomStatus.HYPNOSIS) {
                    if (h_num < h_limit) {
                        DropItem.SetUpDropItem(tardiness, gameObject, ItemSpore, IngredientType.TARDINESS);
                        h_num += 1;
                    }
                } else if (status == MushroomStatus.NOURISHMENT) {
                    if (n_num < n_limit) {
                        DropItem.SetUpDropItem(anger, gameObject, ItemSpore, IngredientType.ANGER);
                        n_num += 1;
                    } 
                } else if (status == MushroomStatus.INVERSE) {
                    if (i_num < i_limit) {
                        DropItem.SetUpDropItem(deserter, gameObject, ItemSpore, IngredientType.DESERTER);
                        i_num += 1;
                    }      
                }
            } else if (sporeType == MushroomStatus.NOURISHMENT) {
                status = MushroomStatus.NOURISHMENT;
                atk = atk*2;
            } else if (sporeType == MushroomStatus.HYPNOSIS) {
                status = MushroomStatus.HYPNOSIS;
                speed = speed/2;
            } else if (sporeType == MushroomStatus.INVERSE) {
                status = MushroomStatus.INVERSE;
                atk = atk/2;
            }
        }
        
    }
}
