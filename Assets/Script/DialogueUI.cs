using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The VIEW for conversations: it only shows things on screen. DialogueRunner decides what to show.
// Put this on your Canvas (NOT on the panel itself, because the panel gets hidden), then fill in the slots.
public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;             // the whole dialogue box
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text hintText;            // "[Space] Continue", shown only when there are no choices
    [SerializeField] private Transform choiceContainer;    // the object that holds the choice buttons
    [SerializeField] private Button choiceButtonPrefab;    // the button template (a prefab from your Project window)

    private readonly List<GameObject> choiceButtons = new List<GameObject>();

    private void Awake()
    {
        panel.SetActive(false); // hidden until a conversation starts
    }

    public void Show(string speaker, string body, List<string> choices, string hint, System.Action<int> onChoice)
    {
        panel.SetActive(true);
        speakerText.text = speaker;
        bodyText.text = body;

        // Throw away last node's buttons and make fresh ones.
        ClearChoices();
        for (int i = 0; i < choices.Count; i++)
        {
            Button button = Instantiate(choiceButtonPrefab, choiceContainer);
            button.GetComponentInChildren<TMP_Text>().text = (i + 1) + ".  " + choices[i];

            int index = i; // copy the number, so each button remembers ITS OWN index
            button.onClick.AddListener(() => onChoice(index));

            choiceButtons.Add(button.gameObject);
        }

        if (hintText != null)
        {
            hintText.gameObject.SetActive(choices.Count == 0);
            hintText.text = hint;
        }

        // Re-measure the box right away so it resizes to fit the new text.
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)panel.transform);
    }

    public void Hide()
    {
        ClearChoices();
        panel.SetActive(false);
    }

    private void ClearChoices()
    {
        foreach (GameObject button in choiceButtons)
        {
            button.SetActive(false); // Destroy happens at end of frame, so hide it now to keep the layout clean
            Destroy(button);
        }
        choiceButtons.Clear();
    }
}
