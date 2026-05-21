using UnityEngine;

public class HealthCollector : MonoBehaviour
{
    [SerializeField]private float healthValue;
    [Header("SFX")]
    [SerializeField] private AudioClip healthsound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            SoundManager.instance.PlaySound(healthsound);
            collision.GetComponent<Health>().AddHealth(healthValue);
            gameObject.SetActive(false);
        }
    }
}
