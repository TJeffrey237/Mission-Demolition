using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class EffectsController : MonoBehaviour
{
    PostProcessVolume volume;
    ColorGrading colorGrading;
    LensDistortion lensDistortion;

    void Start()
    {
        volume = GetComponent<PostProcessVolume>();
        volume.profile.TryGetSettings(out colorGrading);
        volume.profile.TryGetSettings(out lensDistortion);
    }

    void Update()
    {
        // cycling colors
        if (colorGrading != null)
        {
            colorGrading.hueShift.value = Mathf.PingPong(Time.time * 50f, 360f) - 180f;
        }

        // pulsing effect
        if (lensDistortion != null)
        {
            lensDistortion.intensity.value = -50f + (Mathf.Sin(Time.time * 2f) * 20f);
        }
    }
}
