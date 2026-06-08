using UnityEngine;

public class LetterTrigger : MonoBehaviour
{
    public DialogueSystem dialogueSystem;
    public Sprite letterIcon;

    private bool isTriggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;

            DialogueLine[] letterLines = new DialogueLine[]
{
    new DialogueLine { text = "Untuk siapa pun yang menemukan surat ini...", portrait = null },
    new DialogueLine { text = "Aku dijebak di hutan belantara ini .", portrait = null },
    new DialogueLine { text = "Para roh tidak akan membiarkan siapa pun keluar.", portrait = null },
    new DialogueLine { text = "Tolong... selamatkan aku.", portrait = null },
    new DialogueLine { text = "- Tuan Putri", portrait = null }
};

dialogueSystem.StartDialogue("Surat", letterLines);

            gameObject.SetActive(false);
        }
    }
}