using UnityEngine;

public class Lift : MonoBehaviour
{
    [SerializeField] private float movementDistance;
    [SerializeField] private float speed;

    private bool movingUp = true; // variable name එක 'movingRight' සිට 'movingUp' ලෙස වෙනස් කළා පැහැදිලි වීමට
    private float lowerEdge;
    private float upperEdge;
    private Vector3 previousPosition;
    private Vector3 platformVelocity;

    private void Awake()
    {
        lowerEdge = transform.position.y - movementDistance;
        upperEdge = transform.position.y + movementDistance;
        previousPosition = transform.position;
    }

    private void FixedUpdate()
    {
        // Platform movement (Vertical)
        if (movingUp)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y + speed * Time.fixedDeltaTime, transform.position.z);
            if (transform.position.y >= upperEdge) movingUp = false;
        }
        else
        {
            transform.position = new Vector3(transform.position.x, transform.position.y - speed * Time.fixedDeltaTime, transform.position.z);
            if (transform.position.y <= lowerEdge) movingUp = true;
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
                // Move player with lift velocity
                collision.transform.position += new Vector3(0, platformVelocity.y * Time.fixedDeltaTime, 0);
            }
        }
    }

    // --- Gizmos Logic for Vertical Movement ---
    private void OnDrawGizmos()
    {
        // Draw a green line for vertical lift path
        Gizmos.color = Color.red;

        // Calculate visual edges for the editor
        float gizmoLower = transform.position.y - movementDistance;
        float gizmoUpper = transform.position.y + movementDistance;

        // ප්ලැට්ෆෝම් එකේ සිරස් පථය පෙන්වන රේඛාව
        Vector3 startLine = new Vector3(transform.position.x, gizmoLower, transform.position.z);
        Vector3 endLine = new Vector3(transform.position.x, gizmoUpper, transform.position.z);

        Gizmos.DrawLine(startLine, endLine);

        // ඉහළ සහ පහළ සීමාවන් පෙන්වීමට කුඩා රවුම් (Sphere) දෙකක්
        Gizmos.DrawWireSphere(startLine, 0.2f);
        Gizmos.DrawWireSphere(endLine, 0.2f);
    }
}