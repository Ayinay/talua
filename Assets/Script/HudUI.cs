using TMPro;
using UnityEngine;

// The always-on HUD: clock, reputation, and the "[E] Talk to ..." prompt.
// Put this on your GameUI Canvas (next to DialogueUI) and fill in the text slots.
public class HudUI : MonoBehaviour
{
    public static HudUI Instance { get; private set; }

    [SerializeField] private TMP_Text clockText;
    [SerializeField] private TMP_Text reputationText;
    [SerializeField] private TMP_Text reputationChangeText; // flashes e.g. "Town +5   Teresa +10"
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private float changeShowSeconds = 3f;

    private float changeTimer;
    private int lastShownMinute = -1;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
        if (reputationChangeText != null) reputationChangeText.gameObject.SetActive(false);

        // Subscribe in Start so ReputationManager.Instance is guaranteed to exist.
        if (ReputationManager.Instance != null)
        {
            ReputationManager.Instance.OnReputationChanged += HandleReputationChanged;
            RefreshReputation();
        }
    }

    private void OnDestroy()
    {
        if (ReputationManager.Instance != null)
            ReputationManager.Instance.OnReputationChanged -= HandleReputationChanged;
    }

    private void Update()
    {
        UpdateClock();

        // Hide the "+5" feedback after a few seconds.
        if (changeTimer > 0f)
        {
            changeTimer -= Time.deltaTime;
            if (changeTimer <= 0f && reputationChangeText != null)
                reputationChangeText.gameObject.SetActive(false);
        }
    }

    // ---- Clock ----

    private void UpdateClock()
    {
        if (clockText == null || GameClock.Instance == null) return;

        // Only rebuild the text when the displayed minute actually changes.
        int totalMinutes = Mathf.FloorToInt(GameClock.Instance.CurrentHour * 60f);
        if (totalMinutes == lastShownMinute) return;
        lastShownMinute = totalMinutes;

        int hour = totalMinutes / 60;
        int minute = totalMinutes % 60;
        clockText.text = $"{hour:00}:{minute:00}  {PeriodName(hour)}";
    }

    private static string PeriodName(int hour)
    {
        if (hour < 5) return "Night";
        if (hour < 12) return "Morning";
        if (hour < 17) return "Afternoon";
        if (hour < 21) return "Evening";
        return "Night";
    }

    // ---- Reputation ----

    private void HandleReputationChanged(string message)
    {
        RefreshReputation();

        if (reputationChangeText != null)
        {
            reputationChangeText.text = message;
            reputationChangeText.gameObject.SetActive(true);
            changeTimer = changeShowSeconds;
        }
    }

    private void RefreshReputation()
    {
        if (reputationText != null && ReputationManager.Instance != null)
            reputationText.text = "Town reputation: " + ReputationManager.Instance.TownReputation;
    }

    // ---- Interaction prompt (called by Interactor) ----

    public void ShowPrompt(string text)
    {
        if (promptText == null) return;
        promptText.text = text;
        promptText.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
    }
}
