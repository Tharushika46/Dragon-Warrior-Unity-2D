using UnityEngine;

public class PlayerRestore : MonoBehaviour
{
    [Header("SFX")]
    [SerializeField] private AudioClip checkPointsound;
    private Transform currentCheckPoint;
    private Health playerHealth;
    private UI_Manager uiManager;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
        uiManager = FindAnyObjectByType<UI_Manager>();
    }

    private void CheckRespawn()
    {
        if (currentCheckPoint == null)
        {
            //Show game over screen
            uiManager.GameOver();
            return;
        }
        transform.position = currentCheckPoint.position;
        playerHealth.Respawn();
        
        //Move to the camata to the chackpoint
        Camera.main.GetComponent<CameraController>().MoveToNewRoom(currentCheckPoint.parent);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.tag == "checkpoint")
        {
            currentCheckPoint = collision.transform;
            SoundManager.instance.PlaySound(checkPointsound);
            collision.GetComponent<Collider2D>().enabled = false;
            collision.GetComponent<Animator>().SetTrigger("appear");
        }
    }

}
