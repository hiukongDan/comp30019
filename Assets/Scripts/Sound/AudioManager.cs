using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; } 
    public AudioClip menuMusic;
    public AudioClip buttonClickSound;
    public AudioClip level1Dialog;  

    public AudioSource musicSource { get; private set; }
    public AudioSource dialogSource { get; private set; }
    public AudioSource sfxSource { get; private set; }  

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

        musicSource = gameObject.AddComponent<AudioSource>();
        dialogSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>(); 
    }

    void Start()
    {
        menuMusic = Resources.Load<AudioClip>("Sound Effect/background");
        buttonClickSound = Resources.Load<AudioClip>("Sound Effect/button-click");
        level1Dialog = Resources.Load<AudioClip>("Sound Effect/level1-1");  

        // play background music and level1-dialog
        PlayMenuMusic();
        PlayLevel1Dialog();
        PlayButtonClickSound();
    }

    // play background music
    void PlayMenuMusic()
    {
        if (menuMusic != null)
        {
            musicSource.clip = menuMusic;
            musicSource.loop = true;  // play in loop
            musicSource.Play();
        }
    }

    // play level 1 dialogues
   public void PlayLevel1Dialog()
    {
        if (level1Dialog != null && !dialogSource.isPlaying)
        {
            dialogSource.clip = level1Dialog;
            dialogSource.loop = false;  // play once
            dialogSource.Play();
        }
    }

    // play button clicking sound
    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null)
        {
            sfxSource.clip = buttonClickSound;
            sfxSource.loop = false;  // play once
            sfxSource.Play();
        }
    }

    // New: Pause background music
    public void PauseMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Pause();
            Debug.Log("Music Paused");
        }
    }

    // New: Resume background music
    public void ResumeMusic()
    {
        if (!musicSource.isPlaying)
        {
            musicSource.UnPause();
            Debug.Log("Music Resumed");
        }
    }
}


