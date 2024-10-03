using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MushroomMovement : MonoBehaviour
{
    private AudioSource audioSource;    
    private AudioClip movementSound;    
    public float moveSpeed = 2f;        //speed
    public Vector3 moveDirection = Vector3.left;  //direction
    public float moveDistance = 5f;     //distance

    private Vector3 startPosition;
    private float distanceMoved;

    private void Start()
    {
        
        audioSource = GetComponent<AudioSource>();

        
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        
        movementSound = Resources.Load<AudioClip>("Sound effect/fast-crawling");

        
        if (movementSound == null)
        {
            Debug.LogError("Failed to load fast-crawling.wav from Resources/Sound effect folder");
        }

        
        startPosition = transform.position;
    }

    private void Update()
    {
        //update the position
        MoveMushroom();
    }


    private void MoveMushroom()
    {
        //caculate distance
        distanceMoved = Vector3.Distance(startPosition, transform.position);

        
        if (distanceMoved >= moveDistance)
        {
            moveDirection = -moveDirection;
            startPosition = transform.position;  

            
            PlayMovementSound();
        }

        
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
    }

    
    private void PlayMovementSound()
    {
        if (movementSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(movementSound);  
        }
    }
}


