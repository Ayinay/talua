using System;
using UnityEngine;

// Keeps track of in-game time and announces each new hour.
// Put ONE of these on an empty GameObject called "GameClock".
public class GameClock : MonoBehaviour
{
    // A "singleton": one shared instance any script can reach via GameClock.Instance.
    public static GameClock Instance { get; private set; }

    // [SerializeField] shows a private field in the Inspector so you can tweak it.
    [SerializeField] private float realMinutesPerDay = 12f; // how long a full 24h day lasts in real time
    [SerializeField, Range(0f, 24f)] private float startHour = 7f;

    // Other scripts can read this but not change it (private set).
    public float CurrentHour { get; private set; }

    // Set to true to freeze time (for example, during dialogue).
    public bool Paused { get; set; }

    // An event: other scripts subscribe to be told "a new hour started" (passes the hour, 0-23).
    public event Action<int> OnHourChanged;

    private int lastWholeHour;

    private void Awake()
    {
        Instance = this;
        CurrentHour = startHour;
        lastWholeHour = Mathf.FloorToInt(CurrentHour);
    }

    private void Update()
    {
        if (Paused) return; // time is frozen

        // How many game-hours pass per real second.
        float hoursPerSecond = 24f / (realMinutesPerDay * 60f);
        CurrentHour += hoursPerSecond * Time.deltaTime;

        // Wrap around midnight.
        if (CurrentHour >= 24f) CurrentHour -= 24f;

        // Only fire the event when the whole hour number actually changes.
        int wholeHour = Mathf.FloorToInt(CurrentHour);
        if (wholeHour != lastWholeHour)
        {
            lastWholeHour = wholeHour;
            OnHourChanged?.Invoke(wholeHour); // "?." means: only call it if someone is listening
        }
    }
}
