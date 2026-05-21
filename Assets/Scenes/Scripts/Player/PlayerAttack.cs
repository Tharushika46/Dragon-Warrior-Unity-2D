using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] fireballs;
    [SerializeField] private AudioClip firenallsound;

    private Animator anim;
    private ObjectMovement PlayerMovement;
    private float coolDownTimer = Mathf.Infinity;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        PlayerMovement = GetComponent<ObjectMovement>();
    }

    private void Update()
    {
        

        if (Input.GetMouseButton(0) && coolDownTimer > attackCooldown && PlayerMovement.canAttack())
        {
            Attack();
        }

        coolDownTimer += Time.deltaTime; // update cooldown
    }

    private void Attack()
    {
        SoundManager.instance.PlaySound(firenallsound);
        anim.SetTrigger("attack");
        coolDownTimer = 0;

        fireballs[FindFireball()].transform.position = firePoint.position;
        fireballs[FindFireball()].GetComponent<Projectile>().SetDirection(transform.localScale.x);

    }

    private int FindFireball()
    {
        for(int i=0; i<fireballs.Length; i++)
        {
            if(!fireballs[i].activeInHierarchy)
                return i;
            
        }
        return 0;
    }
}
