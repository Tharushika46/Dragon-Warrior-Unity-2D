using System;
using UnityEngine;

public class Spikehead : EnemyDamage
{
    [Header("Spikehead Attributes")]
    private Vector3 destination;
    [SerializeField] private float speed;
    [SerializeField] private float range;
    [SerializeField] private float checkDelay;
    [SerializeField] private LayerMask playerLayer;
    private float checkTimer;
    private Boolean attacking;
    private Vector3[] directions = new Vector3[4];

    [Header("SFX")]
    [SerializeField] private AudioClip impactsound;

    private void OnEnable()
    {
        Stop();
    }

    private void Update()
    {
        if (attacking)
        {
            transform.Translate(destination * Time.deltaTime * speed);
        }
        else
        {
            checkTimer += Time.deltaTime;
            if (checkTimer > checkDelay)
            {
                CheckForPlayer();
            }
        }
    }

    private void CheckForPlayer()
    {
        CalculateDirections();
        for (int i = 0; i < directions.Length; i++)
        {
            Debug.DrawRay(transform.position, directions[i], Color.red, 0.5f);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, directions[i], range, playerLayer);

            if (hit.collider != null && !attacking)
            {
                attacking = true;
                destination = directions[i];
                checkTimer = 0;
                return;
            }
        }
    }

    private void CalculateDirections()
    {
        directions[0] = Vector3.right * range;
        directions[1] = -Vector3.right * range;
        directions[2] = Vector3.up * range;
        directions[3] = -Vector3.up * range;
    }

    private void Stop()
    {
        destination = transform.position;
        attacking = false;
    }

    private new void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        SoundManager.instance.PlaySound(impactsound);
        Stop();
    }

    
    private void OnDrawGizmos()
    {
        
        Gizmos.color = Color.cyan;

        
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * range);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.left * range);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * range);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * range);
    }
}