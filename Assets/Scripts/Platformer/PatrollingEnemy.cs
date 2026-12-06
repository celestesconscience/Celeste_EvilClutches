using UnityEngine;

public class PatrollingEnemy : MonoBehaviour
{
    // ================== PATROLLING ENEMY VARIABLES ==================
    public Transform pointLeft; // The first point between which the enemy patrols
    public Transform pointRight; // The second point between which the enemy patrols
    private Transform currentPoint; // The current point towards which the enemy is moving   
    public float speed = 4f; // The speed at which the enemy moves between points

    // ================== ENEMY STATE VARIABLES ==================
    public bool takingDamage = false;
    public bool isDead = false;

    // ================== PATROLLING ENEMY COMPONENTS ==================
    private Rigidbody2D rb; // The Rigidbody2D component attached to the enemy
    private SpriteRenderer sprite; // The SpriteRenderer component attached to the enemy
    private Animator animator; // The Animator component attached to the enemy

    // ================== SFX ==================
    public AudioClip enemyDeathSound;

    // ================== INITIALIZATION ==========================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        currentPoint = pointRight.transform; // Set the initial current point to the right point
    }

    // Update is called once per frame
    void Update()
    {
        // ================== PATROLLING ENEMY MOVEMENT ==========================
        Vector2 point = currentPoint.position - transform.position; // Calculate the direction vector from the enemy's 
        // current position to the current point

        // Move the enemy towards the current point if it is not taking damage
        if(!takingDamage)
        {
            if(currentPoint == pointRight) // If the current point is the right point
            {   
                rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y); // Move the enemy to the right
            }
            else // If the current point is the left point
            {
                rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y); // Move the enemy to the left
            }
        }
        // If the enemy is taking damage, stop its movement
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // Stop the enemy's horizontal movement
        }

        // If the enemy is dead, destroy it
        if(isDead)
        {
            Destroy(gameObject);
        }

        //================== SWITCHING PATROLLING POINTS ==========================
        if(Mathf.Abs(transform.position.x - currentPoint.position.x) < 0.5f) // If the enemy is close enough to the current point
        {
            // Switch to the other point for patrolling
            if(currentPoint == pointRight)
            {
                currentPoint = pointLeft; // Switch to the left point
                sprite.flipX = true; // Flip the sprite to face left
            }
            else
            {
                currentPoint = pointRight; // Switch to the right point
                sprite.flipX = false; // Flip the sprite to face right
            }
        }
    }

    // ================== ENEMY TAKES DAMAGE ==========================
    public void GotHit()
    {
        animator.Play("EnemyDeath");

        // Play enemy death sound
        if(enemyDeathSound != null)
        {
            AudioSource.PlayClipAtPoint(enemyDeathSound, transform.position, 1f);
        }
    }
} // End of PatrollingEnemy class
