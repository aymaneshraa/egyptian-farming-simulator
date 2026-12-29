using UnityEngine;

public class FarmDayNightCycle : MonoBehaviour
{
    [Range(0f,24f)] public float timeOfDay = 8f;
    public float dayLengthSeconds = 600f;
    public Light sun;
    public bool runClock = true;

    private void Start()
    {
        if (!sun)
        {
            Light[] lights = FindObjectsOfType<Light>();
            foreach (Light candidate in lights)
                if (candidate.type == LightType.Directional) { sun = candidate; break; }
        }
        ApplyLighting();
    }

    private void Update()
    {
        if (runClock && dayLengthSeconds > 0f)
        {
            timeOfDay += 24f / dayLengthSeconds * Time.deltaTime;
            if (timeOfDay >= 24f) timeOfDay -= 24f;
        }
        ApplyLighting();
    }

    private void ApplyLighting()
    {
        float sunAngle = (timeOfDay / 24f) * 360f - 90f;
        if (sun) sun.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);

        float daylight = Mathf.Clamp01(Mathf.Sin((timeOfDay - 6f) / 12f * Mathf.PI));
        daylight = Mathf.Pow(daylight, .65f);
        RenderSettings.ambientLight = Color.Lerp(
            new Color(.035f,.045f,.09f),
            new Color(.72f,.68f,.58f),
            daylight);

        if (sun)
        {
            sun.intensity = Mathf.Lerp(.08f,1.15f,daylight);
            sun.color = Color.Lerp(new Color(.35f,.43f,.7f),new Color(1f,.91f,.76f),daylight);
        }
    }

    public string GetClockText()
    {
        int hour = Mathf.FloorToInt(timeOfDay);
        int minute = Mathf.FloorToInt((timeOfDay-hour)*60f);
        return hour.ToString("00")+":"+minute.ToString("00");
    }
}