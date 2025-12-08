using UnityEngine;
using TMPro;

public class InteractionText : MonoBehaviour
{
    public GameObject interactionUI; // Drag your text UI here
    public KeyCode interactKey = KeyCode.F;

    private bool playerInRange = false;

    void Start()
    {
        interactionUI.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            Debug.Log("Player interacted!");
            // Add your interaction logic here
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            interactionUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactionUI.SetActive(false);
        }
    }
}
