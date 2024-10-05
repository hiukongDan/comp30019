using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootHeight : MonoBehaviour
{
    public float moveSpeed = 1f; // Speed at which the object moves up
    private bool isMoving = false; // Flag to check if the mouse button is pressed
    public Transform referenceObject;
    private Vector3 startPosition;
    public float maxHeight = 100f; 
    public float resetDelay = 0.1f;
    void Start(){
        startPosition = transform.position;
    }

    void Update()
    {
        // Check if the left mouse button is pressed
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
        transform.position = referenceObject.position;
    }
}

