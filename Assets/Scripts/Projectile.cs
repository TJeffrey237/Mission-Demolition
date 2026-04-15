using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    const int LOOKBACK_COUNT = 10;
    static List<Projectile> PROJECTILES = new List<Projectile>();

    [SerializeField]
    private bool _awake = true;
    public bool awake{
        get{return _awake;}
        private set{_awake = value;}
    }

    [Header("Explosion")]
    public float explosionRadius = 10f;
    public float explosionForce = 500f;
    public float explosionUpwardsModifier = 0.4f;

    private Vector3 prevPos;
    private List<float> deltas = new List<float>();
    private Rigidbody rigid;
    private bool hasExploded = false;


    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody>();
        awake = true;
        prevPos = new Vector3(1000,1000,0);
        deltas.Add(1000);
        PROJECTILES.Add(this);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(rigid.isKinematic || !awake) return;

        // Apply wind force if enabled
        if(LevelSettings.S != null && LevelSettings.S.windEnabled)
        {
            rigid.AddForce(LevelSettings.S.windForce);
        }

        Vector3 deltaV3 = transform.position - prevPos;
        deltas.Add(deltaV3.magnitude);
        prevPos = transform.position;

        while (deltas.Count > LOOKBACK_COUNT)
        {
            deltas.RemoveAt(0);
        }
        float maxDelta = 0;
        foreach(float f in deltas)
        {
            if(f>maxDelta) maxDelta = f;
        }
        if(maxDelta <= Physics.sleepThreshold)
        {
            awake = false;
            rigid.Sleep();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(!hasExploded && LevelSettings.S != null && LevelSettings.S.explosionsEnabled)
        {
            hasExploded = true;
            Explode();
        }
    }

    void Explode()
    {
        // Find all colliders within explosion radius
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        
        foreach(Collider col in colliders)
        {
            // Skip the projectile itself and its children
            if(col.gameObject == gameObject || col.transform.IsChildOf(transform))
                continue;
            
            // Skip the slingshot
            if(col.GetComponent<Slingshot>() != null)
                continue;
            
            // Apply explosion force to rigidbodies
            Rigidbody rb = col.GetComponent<Rigidbody>();
            if(rb != null && !rb.isKinematic)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, explosionUpwardsModifier);
            }
        }

        // Destroy the projectile after explosion
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        PROJECTILES.Remove(this);
    }
    static public void DESTROY_PROJECTILES()
    {
        foreach (Projectile p in PROJECTILES)
        {
            Destroy(p.gameObject);
        } 
    }
}
