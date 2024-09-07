using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadybugController : MonoBehaviour
{
    public GameObject player;

    public Animator animator;

    private float speed = 2.0f;

    public float safeDistance = 10.0f; // ladybug run away from player when within this distance 

    public bool runningAway = false;

    public float rotationSpeed = 2.0f;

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

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("collided");
    }
}
