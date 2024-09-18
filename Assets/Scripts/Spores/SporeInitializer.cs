using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SporeInitializer : MonoBehaviour
{
    public float initialSpeed = 10f;  
    public Vector3 launchDirection = Vector3.forward;  

    private Rigidbody rb;

    void Start()
    {
        // add Rigidbody
        rb = gameObject.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        // turn on gravity
        rb.useGravity = true;  

        // add Collider
        SphereCollider collider = gameObject.GetComponent<SphereCollider>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<SphereCollider>();
        }

        collider.isTrigger = false;  

        // set initial speed
        rb.velocity = launchDirection.normalized * initialSpeed;
    }
}
