using UnityEngine;

// Moves the sun across the sky based on the game clock, and dims it at night.
// Put on your Directional Light (the sun).
public class DaylightCycle : MonoBehaviour
{
    [SerializeField] private Light sun; // leave empty to use the Light on this same object
    [SerializeField] private float sunYaw = 30f; // compass direction the sun travels (just a slight angle)

    [Header("Brightness")]
    [SerializeField] private float dayIntensity = 1f;
    [SerializeField, Range(0f, 1f)] private float nightIntensity = 0.1f;

    [Header("Color")]
    [SerializeField] private Color dayColor = Color.white;
    [SerializeField] private Color sunsetColor = new Color(1f, 0.55f, 0.3f); // used near sunrise and sunset

    private void Awake()
    {
        if (sun == null) sun = GetComponent<Light>();
    }

    private void Update()
    {
        if (sun == null || GameClock.Instance == null) return;

        float hour = GameClock.Instance.CurrentHour;

        // Pitch is the up/down angle of the light.
        // 6:00 = 0 (sunrise at the horizon), 12:00 = 90 (straight overhead), 18:00 = 180 (sunset).
        float pitch = (hour - 6f) / 24f * 360f;
        sun.transform.rotation = Quaternion.Euler(pitch, sunYaw, 0f);

        // Sine wave of the sun's height: 0 at 6:00, 1 at noon, 0 at 18:00, -1 at midnight.
        float height = Mathf.Sin((hour - 6f) / 24f * 2f * Mathf.PI);
        float dayAmount = Mathf.Clamp01(height); // 0 at night, 1 at noon

        sun.intensity = Mathf.Lerp(nightIntensity, dayIntensity, dayAmount);

        // Warm orange tint while the sun is low, white when it's high.
        float warmth = 1f - Mathf.Clamp01(dayAmount / 0.35f);
        sun.color = Color.Lerp(dayColor, sunsetColor, warmth);
    }
}
