using System.Runtime.CompilerServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float jumpPower = 10f;
    private Rigidbody2D rb;
    private Animator anim;
    private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    private float wallJumpcooldown;

    [Header("Player Sound")]
    [SerializeField] private AudioClip jumpsound;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        rb.freezeRotation = true;

    }

    private void Update()
    {

        // Move horizontally
        float move = Input.GetAxis("Horizontal");
        
        // Flip the object based on movement direction
        if (move > 0.01f)
        {
            transform.localScale = new Vector3(2, 2, 1);
        }
        else if (move < -0.01f)
        {
            transform.localScale = new Vector3(-2, 2, 1);
        }

        //set animator parameter
        anim.SetBool("walk", move != 0);
        anim.SetBool("ground", isGround());

        //print(onWalk());

        if (wallJumpcooldown > 0.2f)
        {
            rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
            if (onWalk() && !isGround())
            {
                //rb.linearVelocity = new Vector2(-transform.localScale.x * speed, 0);
                //wallJumpcooldown = 0;
                rb.gravityScale = 0;
                rb.linearVelocity = Vector2.zero;
                //anim.SetBool("wall", true);
            }
            else
                rb.gravityScale = 1;
                //anim.SetBool("wall", false);
            
            // Jump when pressing Space
            if (Input.GetKeyDown(KeyCode.W))
                jump();
        }
        else
        {
            wallJumpcooldown += Time.deltaTime;
        }
    }

    // Check if grounded
    private void jump()
    {
        if(isGround()){
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            anim.SetTrigger("jump");
            SoundManager.instance.PlaySound(jumpsound);
        }else if(onWalk() && !isGround())
        {
            wallJumpcooldown = 0;
            rb.linearVelocity = new Vector2( -transform.localScale.x * 2, jumpPower/2);
        }
        
    }

    private bool isGround()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    private bool onWalk()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }
    
    public bool canAttack()
    {
        return isGround() && rb.linearVelocity.y == 0 && !onWalk();
    }
}
