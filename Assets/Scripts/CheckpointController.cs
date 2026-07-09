using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    private DeathManager deathManager;

    void Start()
    {
        deathManager = FindAnyObjectByType<DeathManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // Just tell the death manager to update its position
            deathManager.respawnPosition = transform;
        }
    }
}
