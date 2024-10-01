using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Candle : MonoBehaviour
{
    public ParticleSystem particleSystem;
    public bool triggered = false;  


    private void Start()
    {   

        particleSystem.Stop();
    }


    // private void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("Player") || other.CompareTag("PlayerBodyPart"))  
    //     {
    //         particleSystem.Play();
    //         triggered = true;
    //     }
    // }

 
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("PlayerBodyPart")) 
        {
            particleSystem.Stop(); 
            triggered = false;
        }
    }

    private void OnTriggerStay(Collider other) {
        if (other.CompareTag("Player") || other.CompareTag("PlayerBodyPart"))  
        {
            particleSystem.Play();
            triggered = true;
        }
    }

    private void OnDrawGizmos()
    {
        // Ensure you have the correct collider type here
        SphereCollider sphereCollider = GetComponent<SphereCollider>();
        if (sphereCollider != null)
        {
            Gizmos.color = Color.red;
            // Draw the sphere collider at the correct position, scale it by the GameObject's scale
            Gizmos.DrawWireSphere(sphereCollider.transform.position + sphereCollider.center, sphereCollider.radius * transform.localScale.x);
        }
    }


}
