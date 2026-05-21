using UnityEngine;

public class coinManager : MonoBehaviour
{
    [SerializeField] private float coinValue = 1;
    [Header("SFX")]
    [SerializeField] private AudioClip collectsound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            SoundManager.instance.PlaySound(collectsound);

            
            coin playerInventory = collision.GetComponent<coin>();
            if (playerInventory != null)
            {
                playerInventory.AddCoin(coinValue);
            }
            gameObject.SetActive(false);
        }
    }
}