using TMPro;
using UnityEngine;

public class dialoguemanager : MonoBehaviour

{
    public static dialoguemanager Instance; // Singleton for easy access

    public GameObject dialoguePanel; // UI panel containing the textbox
    public TMP_Text dialogueText;    // TextMeshPro text component

    private void Awake()
    {
        // Ensure only one instance exists
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        dialoguePanel.SetActive(false); // Hide panel at start
    }

    // Show dialogue
    public void ShowDialogue(string text)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = text;
    }

    // Hide dialogue
    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        // Close dialogue when player presses Enter or Escape
        if (dialoguePanel.activeSelf && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)))
        {
            HideDialogue();
        }
    }
}
