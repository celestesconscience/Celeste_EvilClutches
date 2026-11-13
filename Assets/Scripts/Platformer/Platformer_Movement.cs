using NUnit.Framework;
using Unity.ProjectAuditor.Editor.Core;
using UnityEngine;

public class Platformer_Movement : MonoBehaviour
{
    // Movement Variables
    public float moveSpeed = 5f; // The speed at which the character moves horizontally
    public float jumpForce = 10f; // The force applied to the character when jumping
    public float moveDir = 0f; // The direction in which the character is moving horizontally
    public float knockbackForce = 10f;
    private bool gettingKnockBack = false;

    // Components
    private Rigidbody2D rb; // The Rigidbody2D component attached to the character

    // Spawn Location
    private Vector3 spawnLocation;

    // Ground Check Variables
    private bool isGrounded = false; // Indicates whether the character is on the ground
    public Transform groundCheck; // The point from which the ground check is performed
    public float groundCheckRadius = 0.2f; // The radius of the ground check
    public LayerMask groundLayer; // The layer mask for the ground

    // Player Animation Variables
    private Animator animator; // The Animator component attached to the character
    private SpriteRenderer sprite; // The SpriteRenderer component attached to the character

    // SFX Variables
    public GameObject sfxPlayer;


    // ================== INITIALIZATION ==========================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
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
        animator.SetBool("IsJumping", !isGrounded); // Update the animator with the jumping state based on 
        // whether the character is grounded

        // ================== JUMP ==========================
        // Handle jump input
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded) // If the space key is pressed and the character is on the ground
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // Then, Apply jump force
        }
        
        // ================== RESET POSITION ==========================
        // Reset the player's position if they fall below the threshold
        if(transform.position.y < -5.7)
        {
            transform.position = spawnLocation;
        }
    }

    // ================== GROUND CHECK ==========================
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); // Check if the character is on the ground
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
        else if(collision.CompareTag("Enemy") && isGrounded) // Handle collision with the enemy here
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

} // End of Platformer_Movement class
