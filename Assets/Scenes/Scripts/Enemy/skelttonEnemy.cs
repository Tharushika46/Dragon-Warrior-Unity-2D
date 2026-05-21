using UnityEngine;

public class skelttonEnemy : MonoBehaviour
{
    [Header("Attack Parameter")]
    [SerializeField] private float attackCooldown;
    [SerializeField] private float range;
    [SerializeField] private int damage;

    [Header("Collider Parameter")]
    [SerializeField] private float coliderDis;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;
    private float cooldownTimer = Mathf.Infinity;

    [Header("Attack Sound")]
    [SerializeField] private AudioClip attacksound;

    private Animator anim;
    private Health playerHealth;

    private Enemy_Patrol enemyPatrol;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<Enemy_Patrol>();
    }

    private void Update()
    {
        bool canSeePlayer = PlayerInSight();

        if (canSeePlayer)
        {
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer >= attackCooldown && playerHealth.currentHealth > 0)
            {
                cooldownTimer = 0;
                anim.SetTrigger("skel_attack");
                SoundManager.instance.PlaySound(attacksound);
            }
        }
        else
        {
            
            cooldownTimer = attackCooldown;
            anim.ResetTrigger("skel_attack");

            
            anim.SetBool("moving", false);
        }

        if (enemyPatrol != null)
        {
            enemyPatrol.enabled = !canSeePlayer;
        }
    }



    private bool PlayerInSight()
    {
        RaycastHit2D hit = 
            Physics2D.BoxCast(boxCollider.bounds.center + transform.right * range * transform.localScale.x * coliderDis,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z)
            , 0, Vector2.left, 0, playerLayer);

        if(hit.collider != null) playerHealth = hit.transform.GetComponent<Health>();

        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * coliderDis, new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }

    private void DamagePlayer() { 

        //if player still in the range hr take the damage
        if (PlayerInSight())
        {
            playerHealth.takeDamage(damage);
        }
    }

}
