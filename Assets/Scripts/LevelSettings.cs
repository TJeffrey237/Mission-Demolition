using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelSettings : MonoBehaviour
{
    static public LevelSettings S;
    public enum GameDifficulty { Easy, Medium, Hard }

    [Header("AudioControls")]
    public GameDifficulty currentDifficulty;

    [Header("Explosion Settings")]
    public bool explosionsEnabled = true;

    [Header("Wind Settings")]
    public bool windEnabled = false;
    public Vector3 windForce = Vector3.zero;

    void Awake()
    {
        S = this;
        
        // Play background music based on difficulty
        if(AudioManager.S != null)
        {
            AudioManager.S.PlayBackgroundMusic(currentDifficulty.ToString().ToLower());
        }
    }

    void OnDestroy()
    {
        if(S == this)
        {
            S = null;
        }
    }
}
