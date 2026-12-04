using UnityEngine;

public class Platformer_MovingPlatform : MonoBehaviour
{
    // ================== PLATFORM VARIABLES ==================
    public float speed = 2f; // The speed at which the platform moves
    public Vector2 pos1; // The first position of the platform
    public Vector2 pos2; // The second position of the platform
    public Vector3 currentPosition; // The current position of the platform
    private Vector3 pos1_vec, pos2_vec; // The first and second positions of the platform as Vector3

    // ================== INITIALIZATION ==========================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize the positions of the platform
        pos1_vec = new Vector3(pos1.x, pos1.y, 0); // Convert pos1 to Vector3
        pos2_vec = new Vector3(pos2.x, pos2.y, 0); // Convert pos2 to Vector3
        currentPosition = pos1_vec; // Set the current position to pos1_vec
    }

    // Update is called once per frame
    void Update()
    {
        // ================== MOVING PLATFORM ==========================
        // Move the platform towards the current position
        transform.position = Vector2.Lerp(transform.position, currentPosition, speed * Time.deltaTime);
        
        // If the platform is close to the current position
        if(Vector3.Distance(transform.position, currentPosition) < 0.5f)
        {
            // Switch the current position to the other position
            if(currentPosition == pos1_vec) // If the current position is pos1_vec
            {
                currentPosition = pos2_vec; // Move to pos2_vec
            }
            else // If the current position is pos2_vec
            {
                currentPosition = pos1_vec; // Move to pos1_vec
            }
        }
    }
} // End of Platformer_MovingPlatform class