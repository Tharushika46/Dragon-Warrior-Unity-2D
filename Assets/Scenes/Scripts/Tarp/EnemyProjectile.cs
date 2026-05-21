using UnityEngine;

public class EnemyProjectile : EnemyDamage //danage the playerevry time it hits
{
    [SerializeField] private float speed;
    [SerializeField] private float resetTime;
    private float lifetime;
    public void ActivateProjectile()
    {
        // Implementation for setting the projectile's direction
        lifetime = 0;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        //transform.Translate(Vector2.right * speed * Time.deltaTime);
        transform.Translate(speed * Time.deltaTime,0 ,0 );

        lifetime += Time.deltaTime;
        if (lifetime > resetTime)
        {
            gameObject.SetActive(false);
        }
    }

    private new void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        gameObject.SetActive(false);  // when it hits anything, it deactivates
    }
}
