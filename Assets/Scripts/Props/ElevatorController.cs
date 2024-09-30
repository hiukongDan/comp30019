using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorController : MonoBehaviour
{   
    private float FirstStop = -2.87f;
    private float FinalStop = -7.75f;
    private float MovingSpeed = 0.8f;
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool playerOnPlatform = false;
    private float waitTime = 2.0f;
    private bool finished = false;
    private bool stop = false;
    private Coroutine countDown;
    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position;
        targetPosition = new Vector3(startPosition.x, FirstStop, startPosition.z);
        stop = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y <= -2.87f) {
            targetPosition = new Vector3(startPosition.x, FinalStop, startPosition.z);
            waitTime = 3.0f;
            stop = false;
        }
        if (transform.position.y <= -7f) {
            finished = true;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if ((other.CompareTag("Player") || other.CompareTag("PlayerBodyPart")) && !isMoving)
        {
            playerOnPlatform = true;
            countDown = StartCoroutine(StartMovingAfterDelay());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("PlayerBodyPart") && stop)
        {
            playerOnPlatform = false;
            StopCoroutine(countDown);
        }
    }

    IEnumerator StartMovingAfterDelay()
    {
 
        yield return new WaitForSeconds(waitTime);

        if (playerOnPlatform && !finished)
        {
            StartCoroutine(MoveDown());
        }
    }

    IEnumerator MoveDown()
    {
        isMoving = true;

        while (Mathf.Abs(transform.position.y - targetPosition.y) > 0.01f)  // Check if difference is larger than a small threshold
        {
            
            // Move the object towards the target
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, MovingSpeed * Time.deltaTime);
            
            yield return null; // Wait for the next frame
        }

        // Set the final position to the exact target position
        transform.position = targetPosition;

        isMoving = false;
    }
}
