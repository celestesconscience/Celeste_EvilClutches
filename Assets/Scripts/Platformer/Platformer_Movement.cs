using NUnit.Framework;
using Unity.ProjectAuditor.Editor.Core;
using UnityEngine;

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

    // ================== SPEED BOOST VARIABLES ==================
    private bool speedBoost = false;
    private float normalSpeed;
    private float speedBoostTimer = 0f;


    // ================== INITIALIZATION ==========================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
        normalSpeed = moveSpeed; // Store the player's original speed
    }

    // Update is called once per frame
    void Update()
    {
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
        
        // ================== RESET POSITION ==========================
        // Reset the player's position if they fall below the threshold
        if(transform.position.y < -5.7)
        {
            transform.position = spawnLocation;
        }

        // ================== SPEED BOOST TIMER ==================
        if(speedBoost)
        {
            speedBoostTimer -= Time.deltaTime;

            if(speedBoostTimer <= 0)
            {
                speedBoost = false;
                speedBoostTimer = 0;
                moveSpeed = normalSpeed; // Restore normal movement speed
            }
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
        // Handle collision with the coin here
        if(collision.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1f);
            Destroy(collision.gameObject); // Destroy the coin when the player collides with it
        }
        else if(collision.CompareTag("Enemy") && (isGrounded || isOnPlatform)) // Handle collision with the enemy here
        {
            gettingKnockBack = true;

            // Play hurt sound when the player gets knocked back
            AudioSource.PlayClipAtPoint(hurtSound, transform.position, 1f);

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

    // ================== ACTIVATE SPEED BOOST ==================
    public void ActivateSpeedBoost(float multiplier, float duration)
    {
        speedBoost = true;
        speedBoostTimer = duration;
        moveSpeed = normalSpeed * multiplier;

        print("Speed Boost Activated!");
    }
} // End of Platformer_Movement class
