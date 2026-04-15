using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    static public AudioManager S;

    [Header("Background Music")]
    public AudioClip musicEasy;
    public AudioClip musicMedium;
    public AudioClip musicHard;
    
    private AudioSource backgroundMusic;

    void Awake()
    {
        if(S != null)
        {
            Destroy(gameObject);
            return;
        }
        S = this;
        DontDestroyOnLoad(gameObject);
        
        // Create audio source
        backgroundMusic = gameObject.AddComponent<AudioSource>();
        backgroundMusic.loop = true;
        backgroundMusic.volume = 0.5f;
        
        // Listen for scene loads
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void PlayBackgroundMusic(string difficulty)
    {
        AudioClip clip = null;
        
        switch(difficulty.ToLower())
        {
            case "easy":
                clip = musicEasy;
                break;
            case "medium":
                clip = musicMedium;
                break;
            case "hard":
                clip = musicHard;
                break;
        }
        
        if(clip != null && backgroundMusic.clip != clip)
        {
            backgroundMusic.clip = clip;
            backgroundMusic.Play();
        }
    }

    public void StopBackgroundMusic()
    {
        backgroundMusic.Stop();
    }

    public void PauseBackgroundMusic()
    {
        backgroundMusic.Pause();
    }

    public void ResumeBackgroundMusic()
    {
        backgroundMusic.UnPause();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(scene.name == "MainMenu")
        {
            PauseBackgroundMusic();
        }
        else
        {
            ResumeBackgroundMusic();
        }
    }

    void OnDestroy()
    {
        if(S == this)
        {
            S = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}

