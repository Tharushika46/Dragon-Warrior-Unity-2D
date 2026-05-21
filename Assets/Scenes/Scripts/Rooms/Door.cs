using UnityEditor.Rendering;
using UnityEngine;

public class Door : MonoBehaviour
{

    [SerializeField]private Transform PreviousRoom;
    [SerializeField]private Transform NextRoom;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private CameraController cam;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            if(transform.position.x > collision.transform.position.x)
            {
                cam.MoveToNewRoom(NextRoom);
            }
            else
            {
                cam.MoveToNewRoom(PreviousRoom);
            }
        }
    }
}
