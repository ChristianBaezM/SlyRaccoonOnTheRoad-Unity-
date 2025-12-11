using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraCircleOpen : MonoBehaviour
{
    public Volume volume;          // Assign your Global Volume here
    public float duration = 1.5f;  // How long the opening takes (seconds)

    private Vignette vignette;
    private float timer = 0f;

    void Start()
    {
        if (volume == null)
            volume = GetComponent<Volume>();

        if (volume != null && volume.profile.TryGet(out vignette))
        {
            // Start fully closed
            vignette.intensity.Override(1f);   // very dark
            vignette.smoothness.Override(0.9f);
            vignette.rounded.Override(true);
        }
        else
        {
            Debug.LogError("No Vignette found on Volume profile!");
        }
    }

    void Update()
    {
        if (vignette == null) return;

        if (timer < duration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);

            // Fade from 1 ? 0 (closed ? open)
            float newIntensity = Mathf.Lerp(1f, 0f, t);
            vignette.intensity.value = newIntensity;
        }
    }
}
