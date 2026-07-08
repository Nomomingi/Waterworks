using Unity.VisualScripting;
using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    private Animator animator;
    public GameObject button;
    private ButtonSignal buttonSignal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        buttonSignal = button.GetComponent<ButtonSignal>();
    }

    void PlayAnimation()
    {
        animator.SetTrigger("PlayButtonAnim"); // Forgot to rename it in blender.
    }

    // Update is called once per frame
    void Update()
    {
        if (buttonSignal.hasBeenPressed == true)
        {
            PlayAnimation();
            buttonSignal.hasBeenPressed = false; 
        }
    }
}
