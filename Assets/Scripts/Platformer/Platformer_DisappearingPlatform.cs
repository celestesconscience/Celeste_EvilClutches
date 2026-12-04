using UnityEngine;

public class Platformer_DisappearingPlatform : MonoBehaviour
{
    // ================== PLATFORM VARIABLES ==================
    public float disappearWait = 2f; // Time in seconds before the platform disappears after being activated
    public float respawnWait = 4f; // Time in seconds before the platform respawns after disappearing

    private float disappearTimer = 0f; // Timer to track how long the platform has been activated
    private float respawnTimer = 0f; // Timer to track how long the platform has been disappeared

    private bool activated = false; // Flag to indicate if the platform has been activated by the player
    private bool disappeared = false; // Flag to indicate if the platform has disappeared

    // ================== COMPONENTS ==================
    private SpriteRenderer sprite;
    private BoxCollider2D boxCollider;

    // ================== INITIALIZATION ==================
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        // ================== DISAPPEAR TIMER ==================
        if(activated && !disappeared) // If the platform has been activated and hasn't disappeared yet
        {
            // Then, increment the disappear timer -> player has certain amount of time to jump off
            disappearTimer += Time.deltaTime;

            // Change platform color as a warning
            if(disappearTimer >= disappearWait / 2f)
            {
                sprite.color = Color.red;
            }

            // Hide platform when timer reaches wait time
            if(disappearTimer >= disappearWait)
            {
                sprite.enabled = false;
                boxCollider.enabled = false;

                disappeared = true;
                activated = false;

                disappearTimer = 0f;
            }
        }

        // ================== RESPAWN TIMER ==================
        if(disappeared)
        {
            respawnTimer += Time.deltaTime;

            if(respawnTimer >= respawnWait)
            {
                // Bring platform back
                sprite.enabled = true;
                boxCollider.enabled = true;
                sprite.color = Color.white;

                disappeared = false;
                respawnTimer = 0f;
            }
        }
    }

    // ================== PLAYER COLLISION ==================
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            // Check if the player landed on top of the platform
            if(collision.collider.bounds.min.y >= // Check if the bottom of the player is above the top of the platform
               boxCollider.bounds.max.y - 0.15f) // Allow a small margin for error
            {
                activated = true; // Activate the platform to start the disappear timer
            }
        }
    }
} // End of Platformer_DisappearingPlatform class