using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftWalk : MonoBehaviour
{
    public float horizontalInput;
    public float verticalInput;
    public float rotationAngle = 30f; // Angle to rotate the legs
    public float rotationSpeed = 3f;  // Speed of rotation
    private Quaternion OriginalRotation; 
    // Start is called before the first frame update
    void Start()
    {
        OriginalRotation = transform.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        float angle = Mathf.Sin(Time.time * rotationSpeed) * rotationAngle;
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        if (horizontalInput != 0 || verticalInput != 0)
        {
            transform.localRotation = OriginalRotation * Quaternion.Euler(0, 0, angle);
        }
        else
        {
            transform.localRotation = Quaternion.Lerp(transform.localRotation, OriginalRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
