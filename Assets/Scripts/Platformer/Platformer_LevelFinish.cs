using UnityEngine;

public class Platformer_LevelFinish : MonoBehaviour
{
    // ================== TROPHY COLLISION ==================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the player touches the trophy
        if(collision.CompareTag("Player"))
        {
            // Complete the level
            collision.GetComponent<Platformer_Movement>().CompleteLevel();
        }
    }
} // End of Platformer_LevelFinish class