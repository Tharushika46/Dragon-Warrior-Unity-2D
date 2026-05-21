using UnityEngine;

public class Enemy_sideSaw : MonoBehaviour
{
    [SerializeField] private float movementDistance;
    [SerializeField] private float speed;
    [SerializeField] private float damage;

    private bool movingRight = true;
    private float leftEdge;
    private float rightEdge;

    private void Awake()
    {
        leftEdge = transform.position.x - movementDistance;
        rightEdge = transform.position.x + movementDistance;
    }

    private void Update()
    {
        if (movingRight)
        {
            // Move right
            transform.position = new Vector3(transform.position.x + speed * Time.deltaTime, transform.position.y, transform.position.z);

            // If past right limit → switch direction
            if (transform.position.x >= rightEdge)
            {
                movingRight = false;
            }
        }
        else
        {
            // Move left
            transform.position = new Vector3(transform.position.x - speed * Time.deltaTime, transform.position.y, transform.position.z);

            // If past left limit → switch direction
            if (transform.position.x <= leftEdge)
            {
                movingRight = true;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.GetComponent<Health>().takeDamage(damage);
        }
    }

    private void OnDrawGizmos()
    {
        // Draw a line to show the movement path
        Gizmos.color = Color.yellow;

        // ප්ලේ කරන්න කලින් edges ගණනය කරන්න අවශ්‍යයි
        float gizmoLeft = transform.position.x - movementDistance;
        float gizmoRight = transform.position.x + movementDistance;

        // ප්ලැට්ෆෝම් එක යන පාර පෙන්වන රේඛාව (Line)
        Gizmos.DrawLine(new Vector3(gizmoLeft, transform.position.y, transform.position.z),
                       new Vector3(gizmoRight, transform.position.y, transform.position.z));

        // ප්ලැට්ෆෝම් එක නතර වන දෙපැත්තට කුඩා කොටු දෙකක් (Endpoint indicators)
        Gizmos.DrawWireCube(new Vector3(gizmoLeft, transform.position.y, transform.position.z), Vector3.one * 0.3f);
        Gizmos.DrawWireCube(new Vector3(gizmoRight, transform.position.y, transform.position.z), Vector3.one * 0.3f);
    }
}
