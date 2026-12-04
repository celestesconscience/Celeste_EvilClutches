using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // ================== CAMERA FOLLOW VARIABLES ==================
    public float followSpeed = 2f; // The speed at which the camera follows the target
    public Transform target; // The target that the camera follows
    public float yOffset = -4;

    // ================== INITIALIZATION ==========================
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        // ================== CAMERA FOLLOW ==========================
        Vector3 newPos = new Vector3(target.position.x, target.position.y + yOffset, -10f); // Calculate the new position for the camera
        transform.position = Vector3.Slerp(transform.position, newPos, followSpeed * Time.deltaTime); // Smoothly move the camera towards the target
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -3f, 10000f),-10f);

    }
} // End of CameraFollow class