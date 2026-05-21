using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    [Header("Door Movement Settings")]
    [SerializeField] private float openHeight = 3f;
    [SerializeField] private float openSpeed = 2f;

    [Header("Collider Setup")]
    [SerializeField] private BoxCollider2D triggerCollider;

    private Vector3 closedPosition;
    private Vector3 targetPosition;
    private bool isOpen = false;

    private void Start()
    {
        closedPosition = transform.position;
        targetPosition = closedPosition;

        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, openSpeed * Time.deltaTime);
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
        if (isOpen)
            targetPosition = closedPosition + new Vector3(0, openHeight, 0);
        else
            targetPosition = closedPosition;
    }
}