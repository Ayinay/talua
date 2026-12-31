using UnityEngine;

// Makes an NPC talkable. For now, pressing E just logs a message; dialogue comes next.
// Put on the same GameObject as NPCScheduleRunner (it needs a Collider too, the capsule has one).
[RequireComponent(typeof(NPCScheduleRunner))]
public class NPCInteractable : MonoBehaviour, IInteractable
{
    private NPCScheduleRunner runner;

    private void Awake()
    {
        runner = GetComponent<NPCScheduleRunner>();
    }

    public string Prompt => "Talk to " + runner.Data.displayName;

    public void Interact(GameObject interactor)
    {
        NPCData npc = runner.Data;

        // How does this NPC feel about the player right now? (0 if there's no ReputationManager)
        int score = ReputationManager.Instance != null ? ReputationManager.Instance.GetScore(npc.Key) : 0;

        // Friendly / neutral / unfriendly conversation, depending on that score.
        DialogueData conversation = npc.PickDialogue(score);
        if (conversation == null)
        {
            Debug.Log($"{npc.displayName} has no dialogue assigned yet.");
            return;
        }

        bool started = DialogueRunner.Instance.StartDialogue(npc.displayName, npc.Key, conversation, interactor);
        if (!started) return;

        // Stand still and face the player until the conversation ends.
        runner.PauseAndFace(interactor.transform);
        DialogueRunner.Instance.DialogueEnded += HandleDialogueEnded;
    }

    private void HandleDialogueEnded()
    {
        DialogueRunner.Instance.DialogueEnded -= HandleDialogueEnded; // one-shot: stop listening
        runner.Resume();
    }

    // Safety: if this NPC is destroyed mid-conversation, don't leave a dead listener behind.
    private void OnDestroy()
    {
        if (DialogueRunner.Instance != null)
            DialogueRunner.Instance.DialogueEnded -= HandleDialogueEnded;
    }
}
