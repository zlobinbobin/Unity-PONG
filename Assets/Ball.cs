using UnityEngine;

public class Ball : MonoBehaviour
{
    [Header("Ball Settings")]
    [SerializeField] private float initialSpeed = 5f;
    [SerializeField] private float speedIncreaseFactor = 0.2f;
    [SerializeField] private float maxSpeed = 20f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameManager gameManager; // Reference to GameManager handling scores

    private Vector2 initialPosition;
    private float currentSpeed;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
            
        // Find the GameManager if not assigned in inspector
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        initialPosition = transform.position;
        InitializeBall();
    }

    // Initialize or reset the ball's position and velocity
    public void InitializeBall()
    {
        transform.position = initialPosition;
        currentSpeed = initialSpeed;
        rb.linearVelocity = GetRandomDirection() * currentSpeed;
    }

    // Generate a random direction with a bias to avoid straight vertical/horizontal angles
    private Vector2 GetRandomDirection()
    {
        Vector2 direction = Vector2.zero;
        while (Mathf.Abs(direction.x) < 0.2f) // Ensure sufficient horizontal movement
        {
            direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-0.5f, 0.5f)).normalized;
        }
        return direction;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            HandlePaddleCollision(collision);
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            // Optional: Add sound effect or visual effect
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Goal"))
        {
            HandleGoal(collision);
        }
    }

    // Handle collision with paddles to reflect the ball based on hit position
    private void HandlePaddleCollision(Collision2D collision)
    {
        // Calculate reflection angle based on where the ball hit the paddle
        Vector2 paddleCenter = collision.transform.position;
        Vector2 hitPoint = collision.contacts[0].point;
        float paddleHeight = collision.collider.bounds.size.y;
        float offset = (hitPoint.y - paddleCenter.y) / (paddleHeight / 2); // Normalized offset (-1 to 1)

        // Define new direction: reflect horizontally and adjust vertically based on offset
        Vector2 newDirection = new Vector2(-Mathf.Sign(rb.linearVelocity.x), offset).normalized;

        // Increase speed slightly with each paddle hit but cap it
        currentSpeed = Mathf.Min(currentSpeed + speedIncreaseFactor, maxSpeed);
        rb.linearVelocity = newDirection * currentSpeed;

        // Optional: Play sound effect
    }

    // Handle goal collision to update score and reset ball
    private void HandleGoal(Collider2D goal)
    {
        // Determine which player scored based on goal tag or other identifier
        string goalName = goal.gameObject.name;
        if (goalName == "LeftGoal")
        {
            gameManager.PlayerScored(2); // Left goal means player 2 scores
        }
        else if (goalName == "RightGoal")
        {
            gameManager.PlayerScored(1); // Right goal means player 1 scores
        }

        InitializeBall(); // Reset ball after goal
    }

    // Optional: Debugging aid to visualize ball trajectory
    void OnDrawGizmos()
    {
        if (rb != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)rb.linearVelocity.normalized * 2);
        }
    }
}