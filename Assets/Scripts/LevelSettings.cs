using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelSettings : MonoBehaviour
{
    static public LevelSettings S;

    [Header("Explosion Settings")]
    public bool explosionsEnabled = true;

    [Header("Wind Settings")]
    public bool windEnabled = false;
    public Vector3 windForce = Vector3.zero;

    void Awake()
    {
        S = this;
    }

    void OnDestroy()
    {
        if(S == this)
        {
            S = null;
        }
    }
}
