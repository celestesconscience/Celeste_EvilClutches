using UnityEngine;

public class FootCollider : MonoBehaviour
{
    // ======================== VARIABLES ========================
    public float jumpForce = 10f;
    private Rigidbody2D player;

    // ======================== INITIALIZATION ========================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponentInParent<Rigidbody2D>();
    }

    // ======================== COLLISION ========================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Handle collision with the foot collider here
        if(collision.gameObject.CompareTag("Enemy") && player.linearVelocity.y < 0)
        {
            PatrollingEnemy enemy = collision.GetComponent<PatrollingEnemy>();

            // Check if the enemy has not alredy been defeated
            if(enemy != null && !enemy.takingDamage && !enemy.isDead)
            {
                // Bounce the player upweard
                player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce);
                
                // Mark the enemy as taking damage
                enemy.takingDamage = true;

                // Play the enemy's death animation and sound effect
                enemy.GotHit();

                // Award points to the player for defeating the enemy
                player.GetComponent<Platformer_Movement>().AddScore(200);
            }
        }
    }
} // End of FootCollider class
