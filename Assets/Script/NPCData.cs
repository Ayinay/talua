using System;
using System.Collections.Generic;
using UnityEngine;

// One line of an NPC's day: "from this hour, be at this place, doing this".
// [Serializable] lets Unity show it in the Inspector.
[Serializable]
public class ScheduleEntry
{
    [Range(0, 23)] public int startHour;
    public string locationId;   // must match the id on a LocationPoint in the scene
    public string activity;     // e.g. "mending nets" (used later for dialogue/UI)
}

// A ScriptableObject is a data asset that lives in your project, not in a scene.
// Right-click in the Project window > Create > Talua > NPC Data to make one per NPC.
[CreateAssetMenu(menuName = "Talua/NPC Data")]
public class NPCData : ScriptableObject
{
    public string npcId;
    public string displayName;
    public List<ScheduleEntry> schedule = new List<ScheduleEntry>();

    [Header("Dialogue")]
    public DialogueData dialogue;            // used when the NPC feels neutral about you
    public DialogueData friendlyDialogue;    // optional: used when they like you
    public DialogueData unfriendlyDialogue;  // optional: used when they dislike you

    [Header("Reputation thresholds")]
    public int friendlyThreshold = 20;       // score at or above this -> friendly dialogue
    public int unfriendlyThreshold = -20;    // score at or below this -> unfriendly dialogue

    // The key used to remember this NPC in the reputation system.
    // Uses npcId if you filled it in, otherwise the asset's file name.
    public string Key => string.IsNullOrEmpty(npcId) ? name : npcId;

    // Picks which conversation to play based on how this NPC feels about the player.
    // If a variant isn't assigned, falls back to the normal dialogue.
    public DialogueData PickDialogue(int score)
    {
        if (friendlyDialogue != null && score >= friendlyThreshold) return friendlyDialogue;
        if (unfriendlyDialogue != null && score <= unfriendlyThreshold) return unfriendlyDialogue;
        return dialogue;
    }

    // Returns what the NPC should be doing at a given hour.
    // Picks the latest entry that has already started. If none has started yet today
    // (e.g. it's 3am and the first entry is 6am), it wraps to the last entry of the day.
    public ScheduleEntry GetEntryAt(float hour)
    {
        ScheduleEntry best = null;    // latest entry that started at or before 'hour'
        ScheduleEntry latest = null;  // latest entry overall (for the wrap-around case)

        foreach (ScheduleEntry entry in schedule)
        {
            if (entry.startHour <= hour && (best == null || entry.startHour > best.startHour))
                best = entry;
            if (latest == null || entry.startHour > latest.startHour)
                latest = entry;
        }

        return best ?? latest; // "??" means: use 'best', or if it's null, use 'latest'
    }
}
