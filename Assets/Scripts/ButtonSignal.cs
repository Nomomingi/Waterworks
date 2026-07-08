using UnityEngine;

public class ButtonSignal : MonoBehaviour
{
    public bool hasBeenPressed = false;
    private Collider col;

    void Start()
    {
        col = GetComponent<Collider>();
    }

    void OnCollisionEnter(Collision other)
    {
        if (hasBeenPressed) return;

        if (other.gameObject.CompareTag("Player"))
        {
            hasBeenPressed = true;
            Level5Manager.Instance.OnButtonPressed();

            col.enabled = false; 
        }
    }
}