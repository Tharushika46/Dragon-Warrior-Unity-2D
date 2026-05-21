using UnityEngine;

public class flyingBlock : MonoBehaviour
{
    [SerializeField] private float movementDistance;
    [SerializeField] private float speed;

    private bool movingRight = true;
    private float leftEdge;
    private float rightEdge;
    private Vector3 previousPosition;
    private Vector3 platformVelocity;

    private void Awake()
    {
        leftEdge = transform.position.x - movementDistance;
        rightEdge = transform.position.x + movementDistance;
        previousPosition = transform.position;
    }

    private void FixedUpdate()
    {
        // Platform movement logic
        if (movingRight)
        {
            transform.position = new Vector3(transform.position.x + speed * Time.fixedDeltaTime, transform.position.y, transform.position.z);
            if (transform.position.x >= rightEdge) movingRight = false;
        }
        else
        {
            transform.position = new Vector3(transform.position.x - speed * Time.fixedDeltaTime, transform.position.y, transform.position.z);
            if (transform.position.x <= leftEdge) movingRight = true;
        }

        platformVelocity = (transform.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = transform.position;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                collision.transform.position += new Vector3(platformVelocity.x * Time.fixedDeltaTime, 0, 0);
            }
        }
    }

    // --- Gizmos Logic Starts Here ---
    private void OnDrawGizmos()
    {
        // Draw a line to show the movement path
        Gizmos.color = Color.yellow;

        // calculate the edge
        float gizmoLeft = transform.position.x - movementDistance;
        float gizmoRight = transform.position.x + movementDistance;

        // platform line
        Gizmos.DrawLine(new Vector3(gizmoLeft, transform.position.y, transform.position.z),
                       new Vector3(gizmoRight, transform.position.y, transform.position.z));

        Gizmos.DrawWireCube(new Vector3(gizmoLeft, transform.position.y, transform.position.z), Vector3.one * 0.3f);
        Gizmos.DrawWireCube(new Vector3(gizmoRight, transform.position.y, transform.position.z), Vector3.one * 0.3f);
    }
}