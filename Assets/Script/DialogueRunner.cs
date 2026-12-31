using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Runs a conversation: tracks the current node, handles choices, freezes the player and the clock while talking.
// Put ONE of these on an empty GameObject called "DialogueRunner", and drag your Canvas into the "Ui" slot.
// This script is the LOGIC. All drawing is done by DialogueUI.
public class DialogueRunner : MonoBehaviour
{
    public static DialogueRunner Instance { get; private set; }

    [SerializeField] private DialogueUI ui; // the Canvas that has the DialogueUI script

    // True while a conversation is on screen.
    public bool IsTalking => currentNode != null;

    // Fired when a conversation finishes, so NPCs know they can walk off again.
    public event System.Action DialogueEnded;

    private static readonly Key[] NumberKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

    private string speaker;
    private string speakerKey; // the NPC's reputation key
    private DialogueData data;
    private DialogueNode currentNode;
    private GameObject player;
    private int pendingChoice = -1; // set by button clicks, applied safely in Update

    private void Awake()
    {
        Instance = this;
    }

    // Returns true if a conversation actually started.
    public bool StartDialogue(string speakerName, string npcKey, DialogueData dialogue, GameObject playerObject)
    {
        if (IsTalking || dialogue == null || dialogue.nodes.Count == 0) return false;

        if (ui == null)
        {
            Debug.LogError("DialogueRunner has no DialogueUI assigned. Drag your Canvas into the Ui slot.", this);
            return false;
        }

        speaker = speakerName;
        speakerKey = npcKey;
        data = dialogue;
        player = playerObject;

        SetPlayerControl(false);
        if (GameClock.Instance != null) GameClock.Instance.Paused = true; // freeze time while talking
        GoToNode(0);
        return true;
    }

    private void Update()
    {
        if (!IsTalking) return;

        // A button was clicked; handle it here.
        if (pendingChoice >= 0)
        {
            int picked = pendingChoice;
            pendingChoice = -1;
            Choose(picked);
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        DialogueNode node = currentNode;

        // No choices: Space continues (or ends if nextNode is -1).
        if (node.choices.Count == 0)
        {
            if (keyboard.spaceKey.wasPressedThisFrame) GoToNode(node.nextNode);
            return;
        }

        // Choices: number keys 1-4 pick them.
        for (int i = 0; i < node.choices.Count && i < NumberKeys.Length; i++)
        {
            if (keyboard[NumberKeys[i]].wasPressedThisFrame)
            {
                Choose(i);
                return;
            }
        }
    }

    private void Choose(int index)
    {
        if (index < 0 || index >= currentNode.choices.Count) return;

        DialogueChoice choice = currentNode.choices[index];

        // Apply this choice's reputation effects (if a ReputationManager exists in the scene).
        if (ReputationManager.Instance != null)
            ReputationManager.Instance.Apply(speakerKey, choice.townReputationChange, choice.affinityChange);

        GoToNode(choice.nextNode);
    }

    private void GoToNode(int index)
    {
        // Out-of-range (including -1) means the conversation is over.
        if (index < 0 || index >= data.nodes.Count)
        {
            EndDialogue();
            return;
        }

        currentNode = data.nodes[index];
        ShowCurrentNode();
    }

    // Hand the current node to the UI to draw.
    private void ShowCurrentNode()
    {
        List<string> labels = new List<string>();
        foreach (DialogueChoice choice in currentNode.choices)
            labels.Add(choice.text);

        string hint = currentNode.nextNode >= 0 ? "[Space] Continue" : "[Space] Close";

        // When a button is clicked, the UI calls this lambda with the button's number.
        ui.Show(speaker, currentNode.text, labels, hint, index => pendingChoice = index);
    }

    private void EndDialogue()
    {
        currentNode = null;
        data = null;
        ui.Hide();
        SetPlayerControl(true);
        if (GameClock.Instance != null) GameClock.Instance.Paused = false; // time moves again
        player = null;

        DialogueEnded?.Invoke();
    }

    // Turn the player's movement and interaction scripts off while talking, on afterwards.
    private void SetPlayerControl(bool enabled)
    {
        if (player == null) return;

        PlayerController movement = player.GetComponent<PlayerController>();
        if (movement != null) movement.enabled = enabled;

        Interactor interactor = player.GetComponent<Interactor>();
        if (interactor != null) interactor.enabled = enabled;
    }
}
