using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SporeInitializer : MonoBehaviour
{
    void Start()
    {
        public float initialSpeed = 10f;  
        public Vector3 launchDirection = Vector3.forward;  

        private Rigidbody rb;
        
        // add rigidbody
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        // turn on gravity, spore move in parabola
        rb.useGravity = true;  

        // add collider
        SphereCollider collider = gameObject.GetComponent<SphereCollider>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<SphereCollider>();
        }

        // set collider characteristic
        collider.isTrigger = false;  

        // set initial velocity
        rb.velocity = launchDirection.normalized * initialSpeed;
    }
}
