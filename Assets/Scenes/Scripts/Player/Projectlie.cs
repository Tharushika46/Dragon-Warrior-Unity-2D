using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    private Rigidbody2D rb;
    private Animator anim;
    private bool hit;
    private float direction;
    private float lifetime;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (hit) return;
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

        lifetime += Time.deltaTime;
        if (lifetime > 5f)
        {
            gameObject.SetActive(false);
            lifetime = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        hit = true;
        rb.linearVelocity = Vector2.zero; // stop movement
        GetComponent<Collider2D>().enabled = false;
        anim.SetTrigger("explode");

        if (collision.tag == "Enemy")
            collision.GetComponent<Health>().takeDamage(1);
    }

    public void SetDirection(float direction)
    {
        lifetime = 0;
        this.direction = direction;
        gameObject.SetActive(true);
        hit = false;
        GetComponent<Collider2D>().enabled = true;

        float localScaleX = transform.localScale.x;
        if (Mathf.Sign(direction) != Mathf.Sign(localScaleX))
        {
            localScaleX = -localScaleX;
        }
        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
