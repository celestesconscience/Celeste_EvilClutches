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

    // Update is called once per frame
    void Update()
    {
        
    }

    // ======================== COLLISION ========================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Handle collision with the foot collider here
        if(collision.gameObject.CompareTag("Enemy") && player.linearVelocity.y < 0)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce);
            if(collision.GetComponent<PatrollingEnemy>())
            {
                collision.GetComponent<PatrollingEnemy>().GotHit();
            }
        }
    }

} // End of FootCollider class
