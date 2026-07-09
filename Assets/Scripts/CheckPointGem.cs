using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 

public class CheckPointGem : MonoBehaviour
{
    
    public InputAction inputAction;
    public float rotationSpeed = 10f; 
    void Start()
    {
        inputAction = InputSystem.actions.FindAction("Interact");
        
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        transform.Rotate(transform.right, rotationSpeed * Time.deltaTime);
        
        if (inputAction.IsPressed())
        {
            ResetScene();
        }
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
