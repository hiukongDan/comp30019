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
    private NavMeshAgent agent;
    private Controller c;
    


    // mushroom data here
    public float speed = 0.1f;
    public float atk = 1.5f;
    public float trackingDistance = 10.0f;
    private float attackDistance = 1.1f;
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

        agent = GetComponent<NavMeshAgent>();

        Transform parentTransform = player.transform.parent;

        if (parentTransform != null)
        {
            playerParent = parentTransform.gameObject;
            c = playerParent.GetComponent<Controller>();

        }
        origin = Resources.Load<Material>("Materials/Spores/Spore of Warrior Mushroom");
        tardiness = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        anger = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        deserter = Resources.Load<Material>("Materials/Spores/Inverse_spore");
        
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationY;
    }

    // Update is called once per frame
    void Update()
    {   
        
        float distance = Vector3.Distance(gameObject.transform.position, player.transform.position);
        if (distance <= (trackingDistance + attackDistance) && distance > attackDistance) {
            agent.isStopped = false;
            animator.SetBool("isAttacking", false);
            animator.SetBool("isMoving", true);
            agent.SetDestination(player.transform.position);
        } else if (distance <= attackDistance) {
            animator.SetBool("isMoving", false);
            agent.isStopped = true;
            attacking();
        }
    }


    void attacking() {
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        Vector3 direction = (player.transform.position - transform.position).normalized;
        direction.y = 0;
        direction = direction - directionOffset - directionOffset;
        direction = direction.normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        animator.SetBool("isAttacking", true);
        rb.isKinematic = false;
    }


    void OnTriggerEnter(Collider other) {
        if (other.tag == "Player" || other.tag == "PlayerBodyPart") {
            if (c.isInvulnerable == false) {
                c.HP = c.HP - atk;
                StartCoroutine(c.Invulnerable());
            }else {
                return;
            }    
        }
        if (other.tag == "projectile") {
            MushroomStatus sporeType = other.gameObject.GetComponent<MovingForward>().SporeType;
            // play hit mushroom sound
            SoundManager.Instance.PlayHitMushroomSound();
            if (sporeType == MushroomStatus.INITIAL) {
                if (status == MushroomStatus.INITIAL) {
                    if (o_num < o_limit) {
                        DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.WARRIOR_SPORE);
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
