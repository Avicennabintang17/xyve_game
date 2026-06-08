using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueSystem : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Image portrait;

    public AudioSource audioSource;
    public AudioClip typingSound;

    // 🔥 TAMBAHAN
    public PlayerMovement playerMovement;

    private DialogueLine[] lines;
    private int index;

    public float typingSpeed = 0.03f;
    private bool isTyping = false;

    public void StartDialogue(string characterName, DialogueLine[] dialogueLines)
    {
        dialoguePanel.SetActive(true);

        nameText.text = characterName;
        lines = dialogueLines;
        index = 0;

        // 🚫 STOP PLAYER
        if (playerMovement != null)
        {
            playerMovement.canMove = false;
        }

        StopAllCoroutines();
        StartCoroutine(TypeSentence());
    }

    IEnumerator TypeSentence()
    {
        isTyping = true;
        dialogueText.text = "";

        if (lines[index].portrait != null)
        {
            portrait.gameObject.SetActive(true);
            portrait.sprite = lines[index].portrait;
            dialogueText.margin = new Vector4(180, 20, 20, 20);
        }
        else
        {
            portrait.gameObject.SetActive(false);
            dialogueText.margin = new Vector4(20, 20, 20, 20);
        }

        foreach (char letter in lines[index].text.ToCharArray())
        {
            dialogueText.text += letter;

            if (typingSound != null)
            {
                audioSource.PlayOneShot(typingSound);
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    public void NextDialogue()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = lines[index].text;
            isTyping = false;
            return;
        }

        if (index < lines.Length - 1)
        {
            index++;
            StopAllCoroutines();
            StartCoroutine(TypeSentence());
        }
        else
        {
            EndDialogue(); // 🔥 ganti ini
        }
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);

        // ✅ AKTIFKAN PLAYER LAGI
        if (playerMovement != null)
        {
            playerMovement.canMove = true;
        }
    }

    void Update()
    {
        if (dialoguePanel.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            NextDialogue();
        }
    }
}