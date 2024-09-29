using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorController : MonoBehaviour
{   
    private float InitialStop = 1.013f;
    private float FirstStop = 0.4f;
    private float FinalStop = -0.6f;
    private float MovingSpeed = 1.0f;
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool playerOnPlatform = false;
    private float waitTime = 2.0f;
    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position;
        targetPosition = new Vector3(startPosition.x, FirstStop, startPosition.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y <= 0.5f) {
            targetPosition = new Vector3(startPosition.x, FinalStop, startPosition.z);
        }
        // if (transform.position.y <= -0.6f) {
        //     gameObject.SetActive(false);
        // }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("collide");
        if ((other.CompareTag("Player") || other.CompareTag("PlayerBodyPart")) && !isMoving)
        {
            playerOnPlatform = true;
            StartCoroutine(StartMovingAfterDelay());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPlatform = false;
            StopAllCoroutines();
        }
    }

    IEnumerator StartMovingAfterDelay()
    {
 
        yield return new WaitForSeconds(waitTime);

        if (playerOnPlatform)
        {
            StartCoroutine(MoveDown());
        }
    }

    IEnumerator MoveDown()
    {
        isMoving = true;

        while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, MovingSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPosition;

        isMoving = false;
    }
}
