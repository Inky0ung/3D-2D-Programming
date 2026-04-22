using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Sun settings")]
    public Light sun;                
    public float dayLength = 120f;  

    [Header("Intensity settings")]
    public float maxIntensity = 1f;
    public float minIntensity = 0f;

    private float timeOfDay = 0f;

    void Update()
    {
        timeOfDay += Time.deltaTime / dayLength;
        timeOfDay %= 1f;

        float sunAngle = timeOfDay * 360f - 90f;
        sun.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0);

        float intensityMultiplier = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI));

        sun.intensity = Mathf.Lerp(minIntensity, maxIntensity, intensityMultiplier);
    }
}