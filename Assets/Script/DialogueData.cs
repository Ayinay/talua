using System;
using System.Collections.Generic;
using UnityEngine;

// One option the player can pick. nextNode is the INDEX of the node to go to (-1 = end the conversation).
[Serializable]
public class DialogueChoice
{
    public string text;
    public int nextNode = -1;

    // Reputation effects of picking this choice (can be negative).
    public int townReputationChange;  // how the whole town sees you
    public int affinityChange;        // how THIS NPC sees you
}

// One "screen" of conversation: what the NPC says, plus how it continues.
// - If it has choices, the player picks one.
// - If it has no choices, Space moves on to nextNode (-1 = end).
[Serializable]
public class DialogueNode
{
    [TextArea(2, 5)] public string text;
    public int nextNode = -1;
    public List<DialogueChoice> choices = new List<DialogueChoice>();
}

// A whole conversation. Node 0 (the first in the list) is where it always starts.
// Right-click in the Project window > Create > Talua > Dialogue.
[CreateAssetMenu(menuName = "Talua/Dialogue")]
public class DialogueData : ScriptableObject
{
    public List<DialogueNode> nodes = new List<DialogueNode>();
}
