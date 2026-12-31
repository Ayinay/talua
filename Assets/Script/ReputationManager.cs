using System;
using System.Collections.Generic;
using UnityEngine;

// Tracks how the town feels about the player.
// Two layers:
//   - TownReputation: one number for the whole town (-100 to 100)
//   - Affinity: one number per NPC (-100 to 100), for how THAT person feels about you
// Put ONE of these on an empty GameObject called "ReputationManager".
// This script is only the data and logic. HudUI shows it on screen.
public class ReputationManager : MonoBehaviour
{
    public static ReputationManager Instance { get; private set; }

    public const int Min = -100;
    public const int Max = 100;

    public int TownReputation { get; private set; }

    // Fired whenever anything changes. The text describes the change, e.g. "Town +5   teresa +10".
    public event Action<string> OnReputationChanged;

    // npc key -> how they feel about the player. Missing key means 0 (neutral).
    private readonly Dictionary<string, int> affinity = new Dictionary<string, int>();

    private void Awake()
    {
        Instance = this;
    }

    public int GetAffinity(string npcKey)
    {
        affinity.TryGetValue(npcKey, out int value); // value stays 0 if the key isn't there
        return value;
    }

    // How a given NPC feels about you overall: their own opinion plus the town's.
    public int GetScore(string npcKey)
    {
        return GetAffinity(npcKey) + TownReputation;
    }

    public void Apply(string npcKey, int townDelta, int affinityDelta)
    {
        if (townDelta == 0 && affinityDelta == 0) return;

        TownReputation = Mathf.Clamp(TownReputation + townDelta, Min, Max);

        if (affinityDelta != 0 && !string.IsNullOrEmpty(npcKey))
            affinity[npcKey] = Mathf.Clamp(GetAffinity(npcKey) + affinityDelta, Min, Max);

        // Build a short description of what changed, only mentioning the parts that did.
        string message = "";
        if (townDelta != 0) message += "Town " + Signed(townDelta);
        if (affinityDelta != 0) message += (message.Length > 0 ? "   " : "") + npcKey + " " + Signed(affinityDelta);

        OnReputationChanged?.Invoke(message);
    }

    private static string Signed(int n)
    {
        return n > 0 ? "+" + n : n.ToString();
    }
}
