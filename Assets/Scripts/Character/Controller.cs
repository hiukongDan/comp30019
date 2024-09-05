using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    private float walkspeed = 1;
    public float turnSpeed = 300;
    public float verticalInput;
    public float horizontalInput;
    public GameObject spore;
    public Transform sporeSpawnPoint;
    public float sporeSpeed;
    private Vector3 currentPosition;

    public GameObject player;

    public Animator animator;

    void Start()
    {
        if (player != null)
        {
            animator = player.GetComponent<Animator>();
        }
        else
        {
            Debug.LogError("Player missing");
        }
    }

    // Update is called once per frame
    void Update()
    {
        //verticalInput = Input.GetAxis("Vertical");
        //horizontalInput = Input.GetAxis("Horizontal");
        

        // move the plane forward at a constant rate
        //transform.Translate(Vector3.forward* walkspeed  * horizontalInput);

        // tilt the plane up/down based on up/down arrow keys
        //transform.Translate(Vector3.right  * walkspeed * -verticalInput);
    

        bool isAnyKeyPressed = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || 
                               Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) ||
                               Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) ||
                               Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);


        if (animator != null)
        {
            animator.SetBool("is_walking", isAnyKeyPressed);
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            // mouse left clicked
            GameObject go = Instantiate(spore);
            go.SetActive(false);

            go.transform.position = sporeSpawnPoint.position;
            MovingForward mf = go.GetComponent<MovingForward>();
            mf.speed = sporeSpeed;
            mf.direction = transform.forward;

            go.SetActive(true);
        }
        

    }
    
    private void OnDrawGizmos()
    {
        // spawn offset
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(sporeSpawnPoint.position, 0.1f);
    }
}
