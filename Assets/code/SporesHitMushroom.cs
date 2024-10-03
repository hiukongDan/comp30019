using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SporesHitMushroom : MonoBehaviour
{
    private AudioSource audioSource;   
    private AudioClip hitMushroomSound; 

    private void Start()
    {
        
        audioSource = GetComponent<AudioSource>();

        
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        
        hitMushroomSound = Resources.Load<AudioClip>("Sound effect/hit-mushroom");

        
        if (hitMushroomSound == null)
        {
            Debug.LogError("Failed to load hit-mushroom.wav from Resources/Sound effect folder");
        }
    }

    
    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Mushroom"))
        {
            
            PlaySound(hitMushroomSound);  
        }
    }

    
    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip); 
        }
    }
}

