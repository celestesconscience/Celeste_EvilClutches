using UnityEngine;
using UnityEngine.UI;

//DragonMove Class and Functions
public class EC_DragonMove : MonoBehaviour // <-- MonoBehaviour allows Unity to attach script to a GameObject. 
                                       // class acts as a container for the code that will control the dragon's movement and behavior
{
    // =================== VARIABLES ===================
    public float speed = 5; // <-- Speed of the dragon's movement
    public bool goingUp = true; // <-- Direction of the dragon's movement
    public int dragonHealth = 100; // <-- Health variable for dragon
    public EC_PlayerMovement player; // Reference to the player for the final score
    public EC_GameManager gameManager; // Reference to the scene GameManager

    // =================== UI ===================
    public Slider healthBar; // <-- Brings health bar asset

    // =================== SPAWNING ===================
    private float ratTimer = 0; // <-- Timer for spawning rats
    private float fireballTimer = 0; // <-- Timer for spawning fireballs
    private float ratWaitTime = 3; // <-- Time interval for spawning rats
    private float fireballWaitTime = 5; // <-- Time interval for spawning fireballs

    // =================== PREFABS ===================
    public GameObject ratPrefab; // <-- Prefab for the rat GameObject
    public GameObject fireballPrefab; // <-- Prefab for the fireball GameObject

    // =================== INITIALIZATION ===================
    // Start is called when game starts
    void Start()
    {
        healthBar.value = dragonHealth;
    }

    // Update is called once per frame
    void Update()
    {
        // =================== GAME STATE CHECK ===================

        // Stop dragon movement and attacks while paused or after the game ends
        if(Time.timeScale == 0f || gameManager.gameEnded) return;

        // =================== SPAWNING ===================

        //Spawning Rat & Fireball
        ratTimer += Time.deltaTime; // <-- Increment the rat timer by the time elapsed since the last frame
        fireballTimer += Time.deltaTime; // <-- Increment the fireball timer by the time elapsed since the last frame

        if(ratTimer > ratWaitTime) // <-- Check if the rat timer has exceeded the wait time, if it has, spawn a new rat and reset the timer and wait time
        {
            Instantiate(ratPrefab, transform.position, Quaternion.identity); // <-- Create a new instance of the ratPrefab at the dragon's position with no rotation
            ratTimer = 0; // <-- Reset the rat timer to 0
            ratWaitTime = Random.Range(1f, 2f); // <-- Set the next rat spawn time to a random value between 1 and 2 seconds
        }

        if(fireballTimer > fireballWaitTime) // Same as above but for fireball
        {
            Instantiate(fireballPrefab, transform.position, Quaternion.identity);
            fireballTimer = 0;
            fireballWaitTime = Random.Range(1f, 3f);
        }

        // =================== DRAGON MOVEMENT ===================

        // Traveling up
        transform.Translate(transform.up * speed * Time.deltaTime);

        // Stop from going off screen Up
        if(transform.position.y > 4 && goingUp == true)
        {
            goingUp = false;
            speed *= -1;
        }

        // Stop from going off screen Down
       if(transform.position.y < -4 && goingUp == false)
        {
            goingUp = true;
            speed *= -1;
        }
    }

    // =================== DAMAGE HANDLING ===================
    
    // Function to handle damage taken by the dragon
    private void OnTriggerEnter2D(Collider2D collision) // <-- Function that is called when the player collides with another object
    {
        if(Time.timeScale == 0f || gameManager.gameEnded) return;

        if(collision.gameObject.CompareTag("PlayerProjectile")) // <-- Check if the collided object has the tag "PlayerProjectile"
        {      
            if(collision.gameObject.GetComponent<EC_PlayerProjectileMove>() != null) // <-- Check if the collided object has a BatSpitMove component
            {
                dragonHealth -= collision.gameObject.GetComponent<EC_PlayerProjectileMove>().damage; // <-- Subtract the damage dealt by the bat spit projectile from the dragon's health
                healthBar.value = dragonHealth; // <-- Attaches the dragon health variable to the health bar
                Destroy(collision.gameObject); // <-- Destroy the collided object (the bat spit projectile) after it has been processed
            }
        }
    // When dragon health is 0, win stuff happens
        if(dragonHealth <= 0)
        {
            // Tell the GameManager the player won
            gameManager.EndGame(true, player.scoreVal);

            // Remove the dragon immediately, even though time is frozen
            Destroy(gameObject);
        }
    }
}