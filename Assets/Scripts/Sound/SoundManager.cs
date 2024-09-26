using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public AudioClip walkingSound;
    public AudioClip shootingSound;
    public AudioClip hitMushroomSound;
    public AudioClip fastCrawlingSound;
    public AudioClip buttonClickSound;
    public AudioClip flipNoteSound;
    //public AudioClip potionSynSound;
    //public AudioClip drinkPotionSound;
    //public AudioClip playerTransformSound;
    
    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

     void Start()
    {
        // load all audio files
        buttonClickSound = Resources.Load<AudioClip>("Sound Effect/button-click");
        hitMushroomSound = Resources.Load<AudioClip>("Sound Effect/hit-mushroom");
        fastCrawlingSound = Resources.Load<AudioClip>("Sound Effect/fast-crawling");
        walkingSound = Resources.Load<AudioClip>("Sound Effect/floor-walking");
        flipNoteSound = Resources.Load<AudioClip>("Sound Effect/paper");
        //potionSynSound = Resources.Load<AudioClip>("Sound Effect/potionCraftSound");
        //drinkPotionSound = Resources.Load<AudioClip>("Sound Effect/drinkPotionSound");
        //playerTransformSound = Resources.Load<AudioClip>("Sound Effect/playerTransformSound");
        shootingSound = Resources.Load<AudioClip>("Sound Effect/spore-shooting");

        // check if the audio are loaded
        CheckAudioClip(buttonClickSound, "button-click");
        CheckAudioClip(hitMushroomSound, "hit-mushroom");
        CheckAudioClip(fastCrawlingSound, "fast-crawling");
        CheckAudioClip(walkingSound, "floor-walking");
        CheckAudioClip(flipNoteSound, "paper");
        //CheckAudioClip(potionSynSound, "potionSynSound");
        //CheckAudioClip(drinkPotionSound, "drinkPotionSound");
        //CheckAudioClip(playerTransformSound, "playerTransformSound");
        CheckAudioClip(shootingSound, "spore-shooting");
    }

    // check if the files are loaded
    void CheckAudioClip(AudioClip clip, string clipName)
    {
        if (clip == null)
        {
            Debug.LogError($"Failed to load {clipName} from Resources/Sound Effect folder");
        }
    }

    // play button click sound 
    public void PlayButtonClickSound()
    {
        PlaySound(buttonClickSound);
    }

    // play hit mushroom sound
    public void PlayHitMushroomSound()
    {
        if (hitMushroomSound != null)
        {
            audioSource.PlayOneShot(hitMushroomSound);  
        }
    }

    // play walking sound
    public void PlayWalkingSound()
    {
        if (walkingSound != null && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(walkingSound);  
        }
    }

    public void StopWalkingSound()
    {
        if (audioSource.isPlaying && audioSource.clip == walkingSound)
        {
            audioSource.Stop();
        }
    }

    // play ladybug crawling sound
    public void PlayCrawlingSound()
    {
        if (fastCrawlingSound != null && !audioSource.isPlaying)
        {
            audioSource.clip = fastCrawlingSound;
            audioSource.loop = true;  //loop?
            audioSource.Play();
        }
    }

    public void StopCrawlingSound()
    {
        if (audioSource.isPlaying && audioSource.clip == fastCrawlingSound)
        {
            audioSource.Stop();
        }
    }


    // play note sound
    public void PlayFlipNoteSound()
    {
        PlaySound(flipNoteSound);
    }

    // play shooting sound
    public void PlayShootingSound()
    {
         if (shootingSound != null)
    {
        audioSource.PlayOneShot(shootingSound);
    }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("AudioClip is missing!");
        }
    }

}
