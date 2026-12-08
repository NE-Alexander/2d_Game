using UnityEngine;

public class Interactable : MonoBehaviour
{
    [TextArea] public string dialogueText; // Text to display in the textbox
    private bool playerInRange = false;

    void Update()
    {
        // If player is in range and presses E
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
           // DialogueManager.Instance.ShowDialogue(dialogueText);
        }
    }

    // Detect when player enters interaction range
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player entered interaction range.");
        }
    }

    // Detect when player leaves interaction range
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("Player left interaction range.");
        }
    }
}