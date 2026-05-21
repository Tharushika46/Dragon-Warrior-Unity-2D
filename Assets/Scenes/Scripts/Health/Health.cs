using System.Collections;
using Unity.VisualScripting;
using UnityEngine;


public class Health : MonoBehaviour
{
    [Header ("Health")]
    [SerializeField] private float startHealth;
    public float currentHealth{ get; private set; }
    private Animator anim;
    private bool dead;

    [Header ("iFrames")]
    [SerializeField]private float iFrameDuration;
    [SerializeField]private int numberOfFlashes;
    private SpriteRenderer spriteRend;

    [Header("Deeath Sound")]
    [SerializeField] private AudioClip deathsound;
    [SerializeField] private AudioClip hurtsound;
    private void Awake()
    {
        currentHealth = startHealth;
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }
    public void takeDamage(float _damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - _damage ,0 , startHealth);
        //currentHealth -= _damage;

        if(currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            StartCoroutine(Invunerability());
            SoundManager.instance.PlaySound(hurtsound);
        }
        else
        {
            if (!dead)
            {
            
                anim.SetTrigger("die");

                //Deactivate();
                //Player
                if (GetComponent<ObjectMovement>() != null )
                    GetComponent<ObjectMovement>().enabled = false;
                //Enemy
                if (GetComponentInParent<Enemy_Patrol>() != null)
                    GetComponentInParent<Enemy_Patrol>().enabled = false;

                if (GetComponentInChildren<skelttonEnemy>() != null)
                    GetComponentInChildren<skelttonEnemy>().enabled = false;

                dead = true;
                SoundManager.instance.PlaySound(deathsound);
            } 
        }
    }
    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startHealth);
    }

    public void Respawn()
    {
        dead = false;
        AddHealth(startHealth);
        anim.ResetTrigger("die");
        anim.Play("idle");
        StartCoroutine(Invunerability());

        foreach(Behaviour component in GetComponentsInChildren<Behaviour>())
            component.enabled = true;
    }

    private IEnumerator Invunerability()
    {
        Physics2D.IgnoreLayerCollision(8, 9, true);
        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iFrameDuration / (numberOfFlashes * 2));
            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFrameDuration / (numberOfFlashes * 2));
        }
        Physics2D.IgnoreLayerCollision(8, 9, false);
    }
    

}
