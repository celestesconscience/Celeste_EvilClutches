using UnityEngine;
using TMPro;

public class TutorialSign : MonoBehaviour
{
    // ================== SIGN VARIABLES ==================
    [TextArea(2, 4)]
    public string message = "Press SPACE to jump!";

    // ================== UI REFERENCES ==================
    public GameObject tutorialPanel;
    public TextMeshProUGUI tutorialMessage;

    // ================== SFX ==================
    public AudioClip signSound; // Sound played when the player approaches the sign

    // ================== PLAYER ENTERS SIGN AREA ==================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            // Display the sign's message
            tutorialMessage.text = message;
            tutorialPanel.SetActive(true);

            // Play sign notification sound
            if(signSound != null)
            {
                AudioSource.PlayClipAtPoint(signSound, transform.position, 1f);
            }
        }
    }

    // ================== PLAYER LEAVES SIGN AREA ==================
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            tutorialPanel.SetActive(false);
        }
    }
}