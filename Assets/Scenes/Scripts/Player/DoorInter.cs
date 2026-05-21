using UnityEngine;

public class DoorInter : MonoBehaviour
{
    private DoorOpen currentDoor;
    [Header("Door Sound")]
    [SerializeField] private AudioClip doorsound;

    private void Update()
    {
        // Conect to the key
        if (currentDoor != null && Input.GetKeyDown(KeyCode.E))
        {
            currentDoor.ToggleDoor();
            SoundManager.instance.PlaySound(doorsound);

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Door"))
        {
            currentDoor = collision.GetComponent<DoorOpen>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Door"))
        {
            currentDoor = null;
        }
    }
}
