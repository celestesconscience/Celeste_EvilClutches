
using UnityEngine;

public class Platformer_PowerUp : MonoBehaviour
{
    // ================== POWER-UP TYPE ==================
    public bool isFruit = false; // False = Block | True = Fruit

    // ================== BLOCK VARIABLES ==================
    public GameObject fruitPrefab;
    public Transform spawnPoint;
    private bool hasBeenHit = false;

    // ================== FRUIT VARIABLES ==================
    public float speed = 2f;
    public float speedMultiplier = 1.5f;
    public float duration = 8f;
    private bool collected = false;

    // ================== COMPONENTS ==================
    private Rigidbody2D rb;

    // ================== SFX ==================
    public AudioClip hitSound;
    public AudioClip collectSound;

    // ================== INITIALIZATION ==================
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // ================== FRUIT MOVEMENT ==================
    void FixedUpdate()
    {
        if(isFruit)
        {
            // Move fruit to the right while allowing gravity
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);

            // Destroy fruit if it falls off the map
            if(transform.position.y < -5.7f)
            {
                Destroy(gameObject);
            }
        }
    }


    // ================== COLLISION ==================
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Ignore accidental collisions when the level first loads
        if(Time.timeSinceLevelLoad < 0.25f)
        {
            return;
        }

        // ================== BLOCK COLLISION ==================
        if(!isFruit)
        {
            if(collision.gameObject.CompareTag("Player"))
            {
                // Check if the player hits the bottom of the block
                if(collision.collider.bounds.max.y <=
                GetComponent<Collider2D>().bounds.min.y + 0.15f
                && Mathf.Abs(collision.relativeVelocity.y) > 0.5f)
                {
                    // Play bump sound EVERY time the block is hit
                    if(hitSound != null)
                    {
                        AudioSource.PlayClipAtPoint(hitSound, transform.position, 1f);
                    }

                    // Only spawn fruit if the block has never been hit
                    if(!hasBeenHit)
                    {
                        hasBeenHit = true;

                        Instantiate(fruitPrefab, spawnPoint.position, Quaternion.identity);
                    }
                }
            }
        }

        // ================== FRUIT COLLISION ==================
        if(isFruit)
        {
            CollectFruit(collision.collider);
        }
    }

    // ================== TRIGGER COLLISION ==================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(isFruit && Time.timeSinceLevelLoad >= 0.25f)
        {
            CollectFruit(collision);
        }
    }

    // ================== COLLECT FRUIT ==================
    private void CollectFruit(Collider2D collision)
    {
        Platformer_Movement player = collision.GetComponentInParent<Platformer_Movement>();

        if(player != null && !collected)
        {
            collected = true;

            // Activate the player's speed boost
            player.ActivateSpeedBoost(speedMultiplier, duration);

            // Play fruit collection sound
            if(collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position, 1f);
                print("Fruit Collection Sound Played");
            }

            // Destroy the collected fruit
            Destroy(gameObject);
        }
    }
}