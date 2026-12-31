using UnityEngine;
using UnityEngine.InputSystem;

// Finds the nearest interactable thing around the player and triggers it when E is pressed.
// Put on the Player.
public class Interactor : MonoBehaviour
{
    [SerializeField] private float interactRadius = 2f;

    private IInteractable target; // the thing we'd interact with right now (or null)

    private void Update()
    {
        target = FindNearest();

        if (target != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            target.Interact(gameObject);
    }

    private IInteractable FindNearest()
    {
        // Get every collider within the radius around the player.
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius);

        IInteractable best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            // Look on the collider's object and its parents for something interactable.
            IInteractable candidate = hit.GetComponentInParent<IInteractable>();
            if (candidate == null) continue;

            float distance = (hit.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = candidate;
            }
        }
        return best;
    }

    // Temporary on-screen prompt. We'll replace this with real UI when we build dialogue.
    private void OnGUI()
    {
        if (target == null) return;

        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(Screen.width / 2f - 200f, Screen.height - 100f, 400f, 40f), "[E] " + target.Prompt, style);
    }
}
