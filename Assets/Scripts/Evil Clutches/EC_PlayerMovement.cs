using UnityEngine; //Using Unity's Programming tools
using TMPro;

//PlayerMovement Class and Functions
public class EC_PlayerMovement : MonoBehaviour // <-- MonoBehaviour allows Unity to attach script to a GameObject
{
    // =================== VARIABLES ===================
    public float speed = 4; // <-- Speed of the player's movement
    public int scoreVal = 0; // <-- Player's score
    private float scoreChangeTimer = 0;
    public EC_GameManager gameManager; // Reference to the scene GameManager

    // =================== SCORE UI ===================
    public TextMeshProUGUI scoreBox; // <-- Reference to the score display UI element
    public TextMeshProUGUI scoreChange; // <-- Shows score points added or lost

    // =================== BAT SPITPROJECTILE ===================
    public GameObject batspitPrefab; // <-- Reference to the batspit GameObject prefab
    private float batspitCooldown = 0.5f; // <-- Timer for controlling the rate of fire for the bat spit projectile, 
                                         // starts at 1.5 second so the player can'tfire immediately at the start of the game

    // =================== INITIALIZATION ===================
    // Start is called when game starts
    void Start()
    {
        scoreBox.text = "Score: " + scoreVal; // <-- Makes sure when game start, score text is matching score value
        scoreChange.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        // =================== GAME STATE CHECK ===================

        // Stop movement and shooting while paused or after the game ends
        if(Time.timeScale == 0f || gameManager.gameEnded) return;

        // =================== BAT SPIT COOLDOWN ===================

        // Update the batspit cooldown timer
        if(batspitCooldown > 0)
        {
            batspitCooldown -= Time.deltaTime;
        }

        // =================== SCORE CHANGE ===================

        // Update score change timer
        if(scoreChangeTimer > 0)
        {
            scoreChangeTimer -= Time.deltaTime;
        }

        // Clear Placeholder Score Change text at start
        if (scoreChangeTimer <= 0)
        {
            scoreChange.text = "";
        }


        // =================== ATTACK PROJECTILE ===================

        if((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E)) && batspitCooldown <= 0) // <-- Check if the player has pressed the spacebar or E key and if the cooldown timer has expired
        {
            //Spawning Bat Spit Projectile
            Instantiate(batspitPrefab, transform.position, Quaternion.identity); // <-- Create a new instance of the batspitPrefab at the 
                                                                                // player's position with no rotation
            batspitCooldown = 1.5f; // <-- Set the cooldown timer
        }

        // =================== MOVEMENT ===================
        // Traveling up
        if(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(transform.up * speed * Time.deltaTime);
        }

        // Traveling down
        if(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(-transform.up * speed * Time.deltaTime);
        }

        // Traveling left
        if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(-transform.right * speed * Time.deltaTime);
        }

        // Traveling right
        if(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(transform.right * speed * Time.deltaTime);
        }

        // Constrict Movement
        transform.position = new Vector3(
                Mathf.Clamp(transform.position.x, -8f, -4f), // <-- Stop left and right
                Mathf.Clamp(transform.position.y, -4f, 4f), // <-- Stop up and down
                transform.position.z // <-- Keep the z position the same
                );
    }

    // =================== COLLISION DETECTION ===================
    private void OnTriggerEnter2D(Collider2D collision) // <-- Function that is called when the player collides with another object
    {
        if(Time.timeScale == 0f || gameManager.gameEnded) return;

        if(collision.gameObject.CompareTag("Projectile")) // <-- Check if the collided object has the tag "Projectile"
        {      
            if(collision.gameObject.GetComponent<EC_ProjectileMove>() != null) // <-- Check if the collided object has a ProjectileMove component
            {
                scoreVal += collision.gameObject.GetComponent<EC_ProjectileMove>().points; // <-- Add the points from the projectile to the player's score
                scoreBox.text = "Score: " + scoreVal; // <-- Update the score display with the new score
                print(scoreVal); // <-- Print the new score to the console for debugging purposes

                if(collision.gameObject.GetComponent<EC_ProjectileMove>().points >= 0)
                {
                    scoreChange.text = "+" + collision.gameObject.GetComponent<EC_ProjectileMove>().points;
                }                
                else
                {
                    scoreChange.text = "" + collision.gameObject.GetComponent<EC_ProjectileMove>().points;
                }

                scoreChangeTimer = 1.0f; // <-- Reset the score change timer to 1 seconds

                Destroy(collision.gameObject); // <-- Destroy the collided object (the projectile) after it has been processed
            }

            // When player score is 0, lose stuff happens
            if(scoreVal <= 0)
            {
                // Tell the GameManager the player lost
                gameManager.EndGame(false, scoreVal);

                // Remove the player immediately, even though time is frozen
                Destroy(gameObject);
            }
        } 
    }
}