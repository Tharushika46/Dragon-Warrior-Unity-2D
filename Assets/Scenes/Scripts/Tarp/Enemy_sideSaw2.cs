using UnityEngine;
//using UnityEngine.TestTools.Utils;

public class Enemy_sideSaw2 : MonoBehaviour
{
    [SerializeField] private float movementDistance;
    [SerializeField] private float Speed;
    [SerializeField] private float damage;
    private bool movingRight;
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
            if (transform.position.x < rightEdge)
            {
                transform.position = new Vector3(transform.position.x + Speed * Time.deltaTime, transform.position.y, transform.position.z);
            }
            else
            {
                movingRight = false;
                
            }
        }
        else
        {
            if (transform.position.x > leftEdge)
            {
                transform.position = new Vector3(transform.position.x - Speed * Time.deltaTime, transform.position.y, transform.position.z);
            }
            else
            {
                movingRight = true;
                
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            collision.GetComponent<Health>().takeDamage(damage);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        float gizmoLeft = transform.position.x - movementDistance;
        float gizmoRight = transform.position.x + movementDistance;

        Gizmos.DrawLine(new Vector3(gizmoLeft, transform.position.y, transform.position.z),
                       new Vector3(gizmoRight, transform.position.y, transform.position.z));

        Gizmos.DrawWireCube(new Vector3(gizmoLeft, transform.position.y, transform.position.z), Vector3.one * 0.3f);
        Gizmos.DrawWireCube(new Vector3(gizmoRight, transform.position.y, transform.position.z), Vector3.one * 0.3f);
    }
}
