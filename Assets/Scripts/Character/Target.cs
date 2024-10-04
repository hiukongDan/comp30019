using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    public float moveSpeed = 1f; // Speed at which the object moves up
    private bool isMoving = false; // Flag to check if the mouse button is pressed
    public float maxHeight = 100f; 
    public float resetDelay = 0.1f;
    public Transform referenceObject;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0)) // 0 is for left mouse button
        {
            isMoving = true; // Set the flag to true
           if (transform.position.y < maxHeight)
            {
                transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            }
        }
        else if (isMoving) // Check if the button is released
        {
            isMoving = false; // Reset the flag
            StartCoroutine(ResetPosition()); // Call the reset position function
        }
    }
    private IEnumerator ResetPosition()
    {
        yield return new WaitForSeconds(resetDelay);
        Vector3 newPosition = transform.position;
        newPosition.y = referenceObject.position.y;
        transform.position = newPosition;
    }
}
