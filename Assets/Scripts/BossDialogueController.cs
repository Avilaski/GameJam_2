
using UnityEngine;
using TMPro;

public class BossDialogueController : MonoBehaviour
{
    [Header("Dialogue References")]
    public TMP_Text dialogueText;

    [Header("Default Dialogue")]
    [TextArea(2, 4)]
    public string defaultDialogue =
        "Ah... a challenger. How delightful.";

    [Header("Button Hover Dialogues")]
    [TextArea(2, 4)]
    public string startDialogue =
        "You actually intend to fight me?";

    [TextArea(2, 4)]
    public string settingsDialogue =
        "Adjusting your settings won't improve your odds.";

    [TextArea(2, 4)]
    public string exitDialogue =
        "Leaving already? I'm afraid I can't allow that.";

    void Start()
    {
        ShowDefaultDialogue();
    }

    public void ShowDefaultDialogue()
    {
        dialogueText.text = defaultDialogue;
    }

    public void ShowStartDialogue()
    {
        dialogueText.text = startDialogue;
    }

    public void ShowExitDialogue()
    {
        dialogueText.text = exitDialogue;
    }
}
