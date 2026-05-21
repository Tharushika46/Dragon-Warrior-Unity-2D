using UnityEngine;
using UnityEngine.UI;

public class selectionArrow : MonoBehaviour
{
    private RectTransform rect;
    private int currentPosition;
    [SerializeField] private RectTransform[] option;
    [Header("SFX")]
    [SerializeField] private AudioClip changeSound;
    [SerializeField] private AudioClip interactSound;
    
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        //change the position of the arrow
        if(Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            ChangePosition(-1);
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            ChangePosition(1);

        //Interact with option
        if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    private void ChangePosition(int _change)
    {
        currentPosition += _change;

        if(_change != 0)
            SoundManager.instance.PlaySound(changeSound);
        

        if(currentPosition < 0)
        {
            currentPosition = option.Length - 1;
        }else if (currentPosition > option.Length - 1)
        {
            currentPosition = 0;
        }
            //Assign the y position to thr current option
            rect.position = new Vector3(rect.position.x, option[currentPosition].position.y, 0);
    }

    private void Interact()
    {
        SoundManager.instance.PlaySound(interactSound);

        //access the button component on each option
        option[currentPosition].GetComponent<Button>().onClick.Invoke();
    }
}
