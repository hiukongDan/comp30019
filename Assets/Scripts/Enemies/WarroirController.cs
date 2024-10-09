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
    public float speed = 1.0f;
    public float atk = 1.0f;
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
    private MushroomStatus sporeTypeCollision = MushroomStatus.INITIAL;
    private int count = 0;
    public ParticleSystem particleSystem;

    
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        
        player = GameObject.FindWithTag("Player");

        agent = GetComponent<NavMeshAgent>();

        c = player.GetComponent<Controller>();
        particleSystem.Stop();
        origin = Resources.Load<Material>("Materials/Spores/Spore of Warrior Mushroom");
        tardiness = Resources.Load<Material>("Materials/Spores/Hypnosis_spore");
        anger = Resources.Load<Material>("Materials/Spores/Nourishment_spore");
        deserter = Resources.Load<Material>("Materials/Spores/Inverse_spore");
        
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationY;
        agent.isStopped = false;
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
            c.UpdateHP(c.HP-atk);  
        }
        if (other.tag == "projectile") {
            MushroomStatus sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
            // play hit mushroom sound
            Affected();
            
        }
        
    }

    void Affected() {
        if (sporeTypeCollision == MushroomStatus.INITIAL) {
            if (status == MushroomStatus.INITIAL) {
                if (o_num < o_limit) {
                    DropItem.SetUpDropItem(origin, gameObject, ItemSpore, IngredientType.WARRIOR_SPORE);
                    o_num += 1;
                }
                particleSystem.Stop();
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
            count += 1;
            if (status != MushroomStatus.INITIAL && count >= 2) {
                status = MushroomStatus.INITIAL;
                particleSystem.Stop();
                count = 0;
            }
        } else if (sporeTypeCollision == MushroomStatus.NOURISHMENT) {
            status = MushroomStatus.NOURISHMENT;
            if (atk != 0) {
                atk = atk*2;
            }else {
                atk = 1.0f;
            }
            ChangeParticleColor(Color.green);
            particleSystem.Play();
            animator.SetBool("isMoving", true);
        } else if (sporeTypeCollision == MushroomStatus.HYPNOSIS) {
            status = MushroomStatus.HYPNOSIS;
            agent.isStopped = true;
            atk = 0f;
            animator.SetBool("isAttacking", false);
            animator.SetBool("isMoving", false);
            ChangeParticleColor(Color.blue);
            particleSystem.Play();
        } else if (sporeTypeCollision == MushroomStatus.INVERSE) {
            status = MushroomStatus.INVERSE;
            if (atk != 0) {
                atk = atk/2;
            }else {
                atk = 0.5f;
            }
            animator.SetBool("isMoving", true);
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
