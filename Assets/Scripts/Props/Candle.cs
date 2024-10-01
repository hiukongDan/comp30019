using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Candle : MonoBehaviour
{
    public ParticleSystem particleSystem;  


    private void Start()
    {   

        particleSystem.Stop();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("PlayerBodyPart"))  
        {
            particleSystem.Play();
        }
    }

 
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("PlayerBodyPart")) 
        {
            particleSystem.Stop(); 
        }
    }
}
