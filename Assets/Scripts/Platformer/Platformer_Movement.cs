using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Platformer_Movement : MonoBehaviour
{

    // ================== PLAYER VARIABLES ==================
    public float moveSpeed = 5f; // The speed at which the character moves horizontally
    public float jumpForce = 10f; // The force applied to the character when jumping
    public float moveDir = 0f; // The direction in which the character is moving horizontally
    public float knockbackForce = 10f;
    private bool gettingKnockBack = false;

    // ================== SPAWN VARIABLES ==================
    private Vector3 spawnLocation;

    // ================== CHECKPOINT UI ==================
    public GameObject checkpointReachedText;
    public float checkpointNotificationDuration = 2f;
    private float checkpointTimer = 0f;

    // ================== GROUND CHECK VARIABLES ==================
    private bool isGrounded = false; // Indicates whether the character is on the ground
    private bool isOnPlatform = false; // Indicates whether the character is on a moving platform
    public Transform groundCheck; // The point from which the ground check is performed
    public float groundCheckRadius = 0.2f; // The radius of the ground check
    public LayerMask groundLayer; // The layer mask for the ground
    public LayerMask platformLayer; // The layer mask for the moving platforms

    // ================== COMPONENTS ==================
    private Rigidbody2D rb; // The Rigidbody2D component attached to the character
    private Animator animator; // The Animator component attached to the character
    private SpriteRenderer sprite; // The SpriteRenderer component attached to the character

    // ================== SFX VARIABLES ==================
    public GameObject sfxPlayer;
    public AudioClip jumpSound; // Plays when the player jumps
    public AudioClip hurtSound; // Plays when the player takes damage

    // ================== POWER UP: SPEED BOOST VARIABLES ==================
    private bool speedBoost = false;
    private float normalSpeed;
    private float speedBoostTimer = 0f;

    // ================== SPEED BOOST UI ==================
    public GameObject speedBoostActivatedText;
    public GameObject speedBoostPanel;
    public TextMeshProUGUI speedBoostTimerText;

    // Activation notification timer
    public float notificationDuration = 2f;
    private float notificationTimer = 0f;

    // ================== SCORE VARIABLES ==================
    public int scoreVal = 0; // Stores the player's current score
    public TextMeshProUGUI scoreText; // Displays the score during gameplay
    public TextMeshProUGUI finalScoreText; // Displays the final score on Game Over

    // ================== HEALTH VARIABLES ==================
    public int livesremaining = 3; // Number of hearts remaining
    public Image[] lives; // References to the heart UI images

    // ================== DAMAGE COOLDOWN ==================
    public float damageCooldown = 1.5f; // Time in seconds before the player can take damage again
    private float damageTimer = 0f; // Timer to track how long since the player last took damage

    // ================== HEALTH SFX ==================
    public AudioClip heartLostSound;
    public AudioClip gameOverSound;

    // ================== GAME OVER ==================
    public GameObject gameOverOverlay;

    // ================== LEVEL COMPLETE ==================
    public GameObject levelCompleteOverlay;
    public TextMeshProUGUI levelCompleteScoreText;
    public AudioClip levelCompleteSound;
    private bool levelCompleted = false;

    // ================== BACKGROUND MUSIC ==================
    public AudioSource backgroundMusic;

    // ================== INITIALIZATION ==========================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
        normalSpeed = moveSpeed; // Store the player's original speed
        gameOverOverlay.SetActive(false); // Hide Game Over at the start
        Time.timeScale = 1f; // Make sure the game is running
        scoreText.text = "SCORE: " + scoreVal; // Display the starting score
        levelCompleteOverlay.SetActive(false); // Hide Level Complete overlay
        checkpointReachedText.SetActive(false); // Hide checkpoint notification at the start
        speedBoostActivatedText.SetActive(false); // Hide speed boost UI at the start
        speedBoostPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // Stop player controls when paused or when the game ends
        if(livesremaining <= 0 || levelCompleted || Time.timeScale == 0f)
        {
            return;
        }

        // ================== MOVEMENT ==========================
        // Handle horizontal movement input
        if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveDir= -1f; // Move left
        if(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveDir = 1f; // Move right
        if(
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.LeftArrow) && !Input.GetKey(KeyCode.RightArrow)) || // No keys pressed
            ((Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) && (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))) // Both left and right keys pressed
        ) {
            // Stop horizontal movement if no keys are pressed or both left and right keys are pressed
            moveDir = 0;
        }

        // Apply horizontal movement
        if(!gettingKnockBack)
        {
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        }

        // ================== ANIMATION ==========================
        if(rb.linearVelocity.x < 0)
        {
            sprite.flipX = true; // Flip the sprite to face right when moving right
        }
        else if(rb.linearVelocity.x > 0)
        {
            sprite.flipX = false; // Flip the sprite to face left when moving left
        }

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x)); // Update the animator with the absolute value of 
        // moveDir to reflect movement speed

        if(isGrounded || isOnPlatform)
        {
            animator.SetBool("IsJumping", false); // Update the animator with the jumping state based on 
            // whether the character is grounded
        }
        else
        {
            animator.SetBool("IsJumping", true); // Update the animator with the jumping state based on 
            // whether the character is grounded
        }

        // animator.SetBool("IsJumping", !isGrounded); // Update the animator with the jumping state based on 
        // // whether the character is grounded

        // ================== JUMP ==========================
        // Handle jump input
        if(Input.GetKeyDown(KeyCode.Space) && (isGrounded || isOnPlatform)) // If the space key is pressed and the character is on the ground or a moving platform
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // Then, Apply jump force

            // Play jump sound effect
            AudioSource.PlayClipAtPoint(jumpSound, transform.position, 1f);
        }
        
        // ================== RESPAWN PLAYER ==================
        if(transform.position.y < -5.7f)
        {
            // Remove one heart for falling off the map
            LoseHeart();

            // Only respawn if the player still has lives
            if(livesremaining > 0)
            {
                // Detach from moving platforms
                transform.SetParent(null); // Detach GameObject from any parent (moving platform) to avoid inheriting its movement
                // This is so that the player doesn't get stuck on a moving platform after respawning (since it became a child)

                // Return to the starting position
                transform.position = spawnLocation;

                // Reset movement and knockback
                rb.linearVelocity = Vector2.zero;
                gettingKnockBack = false;
            }
        }

        // ================== SPEED BOOST TIMER ==================
        if(speedBoost)
        {
            // Count down the remaining boost duration
            speedBoostTimer -= Time.deltaTime;

            // Update the countdown text
            speedBoostTimerText.text = Mathf.Max(0f, speedBoostTimer).ToString("F1") + "s";

            // Check if the speed boost has expired
            if(speedBoostTimer <= 0)
            {
                speedBoost = false;
                speedBoostTimer = 0f;

                // Restore normal movement speed
                moveSpeed = normalSpeed;

                // Hide the speed boost UI
                speedBoostPanel.SetActive(false);
                speedBoostActivatedText.SetActive(false);
                notificationTimer = 0f;
            }
        }

        // ================== SPEED BOOST NOTIFICATION ==================
        if(notificationTimer > 0)
        {
            notificationTimer -= Time.deltaTime;

            // Hide the activation message after two seconds
            if(notificationTimer <= 0)
            {
                speedBoostActivatedText.SetActive(false);
            }
        }

        // ================== CHECKPOINT NOTIFICATION ==================
        if(checkpointTimer > 0)
        {
            checkpointTimer -= Time.deltaTime;

            if(checkpointTimer <= 0)
            {
                checkpointReachedText.SetActive(false);
            }
        }

        // ================== DAMAGE COOLDOWN ==================
        if(damageTimer > 0)
        {
            damageTimer -= Time.deltaTime;
        }

    }

    // ================== GROUND CHECK ==========================
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); // Check if the character is on the ground
        isOnPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer); // Check if the character is on a moving platform
        
        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer); // Check if the character is on a moving platform
        if(isOnPlatform)
        {
            transform.SetParent(platform.transform); // Set the character's parent to the moving platform to follow its movement
        }
        else
        {
            transform.SetParent(null); // Reset the character's parent to null when not on a moving platform
        }

        if(isGrounded)
        {
            gettingKnockBack = false;
        }
    }


    // ================== COLLISION ==========================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Update the player's respawn location
        // ================== CHECKPOINT COLLISION ==================
        if(collision.CompareTag("Checkpoint"))
        {
            // Only activate if this is a different checkpoint
            if(spawnLocation != collision.transform.position)
            {
                // Update respawn location
                spawnLocation = collision.transform.position;

                // Show checkpoint notification
                checkpointReachedText.SetActive(true);
                checkpointTimer = checkpointNotificationDuration;

                print("Checkpoint Activated!");
            }
        }

        // Handle collision with the coin here
        else if(collision.CompareTag("Coin"))
        {
            AddScore(100); // Add 100 points to the player's score when collecting a coin

            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1f);
            Destroy(collision.gameObject); // Destroy the coin when the player collides with it
        }
        
        else if(collision.CompareTag("Enemy") &&
                (isGrounded || isOnPlatform) &&
                damageTimer <= 0 &&
                livesremaining > 0)
        {
            // Remove one heart
            LoseHeart();

            // Play hurt sound
            if(hurtSound != null)
            {
                AudioSource.PlayClipAtPoint(hurtSound, transform.position, 1f);
            }

            // Only apply knockback if the player is still alive
            if(livesremaining > 0)
            {
                gettingKnockBack = true;

                if(collision.transform.position.x < transform.position.x)
                {
                    rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
                }
                else
                {
                    rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
                }
            }
        }
    }


    // ================== ACTIVATE SPEED BOOST ==================
    public void ActivateSpeedBoost(float multiplier, float duration)
    {
        // Activate the speed boost
        speedBoost = true;
        speedBoostTimer = duration;
        moveSpeed = normalSpeed * multiplier;

        // Show the activation notification
        speedBoostActivatedText.SetActive(true);
        notificationTimer = notificationDuration;

        // Show the countdown panel
        speedBoostPanel.SetActive(true);
        speedBoostTimerText.text = speedBoostTimer.ToString("F1") + "s";

        print("Speed Boost Activated!");
    }

    // ================== LOSE HEART ==================
    public void LoseHeart()
    {
        if(livesremaining > 0)
        {
            // Remove one life
            livesremaining -= 1;

            // Hide the corresponding heart image
            lives[livesremaining].enabled = false;

            // Start damage cooldown
            damageTimer = damageCooldown;

            // Play heart lost sound
            if(heartLostSound != null)
            {
                AudioSource.PlayClipAtPoint(heartLostSound, transform.position, 1f);
            }

            // Check if the player has run out of lives
            if(livesremaining <= 0)
            {
                GameOver();
            }
        }
    }

    // ================== GAME OVER ==================
    public void GameOver()
    {
        // Stop player movement
        rb.linearVelocity = Vector2.zero;

        // Display final score
        finalScoreText.text = "Final Score: " + scoreVal;

        // Stop background music
         if(backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        // Display Game Over screen
        gameOverOverlay.SetActive(true);

        // Play Game Over sound
        if(gameOverSound != null)
        {
            AudioSource.PlayClipAtPoint(gameOverSound, transform.position, 1f);
        }

        // Freeze gameplay
        Time.timeScale = 0f;
    }

    // ================== RESTART GAME ==================
    public void RestartGame()
    {
        // Resume time
        Time.timeScale = 1f;

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ================== ADD SCORE ==================
    public void AddScore(int points)
    {
        scoreVal += points; // Add points to the player's current score
        scoreText.text = "SCORE: " + scoreVal; // Update the score UI
    }

    // ================== LEVEL COMPLETE ==================
    public void CompleteLevel()
    {
        if(!levelCompleted && livesremaining > 0)
        {
            levelCompleted = true; // Mark the level as completed

            // Stop player movement
            rb.linearVelocity = Vector2.zero;

            // Display final score
            levelCompleteScoreText.text = "Final Score: " + scoreVal;

            // Show Level Complete overlay
            levelCompleteOverlay.SetActive(true);

            // Stop background music
            if(backgroundMusic != null)
            {
                backgroundMusic.Stop();
            }

            // Play victory sound
            if(levelCompleteSound != null)
            {
                AudioSource.PlayClipAtPoint(levelCompleteSound, transform.position, 1f);
            }

            // Freeze the game
            Time.timeScale = 0f;
        }
    }
} // End of Platformer_Movement class