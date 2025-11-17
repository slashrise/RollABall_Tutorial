using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public float forwardForce = 10f;    // This is now a SPEED in m/s
    public float sidewaysForce = 5f;   // This is also a SPEED in m/s
    private float moveInput;

    void Start()
    {
        // We no longer need the initial push here
    }

    void Update()
    {
        // Get input in Update for best responsiveness
        moveInput = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        // We directly control the velocity for a snappy, arcade feel.
        // We preserve the current vertical velocity to allow for jumping/falling.
        rb.velocity = new Vector3(moveInput * sidewaysForce, rb.velocity.y, forwardForce);
        if (rb.position.y < -1f)
        {
            // Use the GameManager singleton to end the game
            GameManager.instance.EndGame();
        }
    }
}