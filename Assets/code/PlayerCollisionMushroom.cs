using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollisionMushroom : MonoBehaviour
{
    private AudioSource audioSource;    
    private AudioClip collisionMushroomSound; 

    private void Start()
    {
        
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        
        collisionMushroomSound = Resources.Load<AudioClip>("sound effect/collision-mushroom");

        if (collisionMushroomSound == null) //if failed loading then report error
        {
            Debug.LogError("Failed to load hit-mushroom.wav from Resources/sound effect folder");
        }
    }


    private void OnCollisionEnter(Collision collision)// if player touch mushroom then sound
    {
        if (collision.gameObject.CompareTag("Mushroom"))
        {
            PlaySound(collisionMushroomSound); 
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

