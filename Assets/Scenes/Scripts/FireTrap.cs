using System.Collections;
using UnityEngine;

public class FireTrap : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private float activationDelay = 1f;
    [SerializeField] private float activeTime = 2f;

    private Animator anim;
    private SpriteRenderer spriteRend;
    private bool triggered;
    private bool active;

    [Header("SFX")]
    [SerializeField] private AudioClip firesound;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Start trap if not already running
            if (!triggered)
                StartCoroutine(ActivateFireTrap());

            // If trap is active → damage the player
            if (active)
                collision.GetComponent<Health>().takeDamage(damage);
        }
    }

    private IEnumerator ActivateFireTrap()
    {
        triggered = true;

        // Warning effect
        spriteRend.color = Color.red;

        yield return new WaitForSeconds(activationDelay);
        SoundManager.instance.PlaySound(firesound);
        // Activate trap
        spriteRend.color = Color.white;
        active = true;
        anim.SetBool("activated", true);

        yield return new WaitForSeconds(activeTime);

        // Deactivate trap
        active = false;
        triggered = false;
        anim.SetBool("activated", false);
    }
}
