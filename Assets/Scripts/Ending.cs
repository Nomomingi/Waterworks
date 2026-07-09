using UnityEngine;

public class Ending : MonoBehaviour
{
    private PlayerController player;

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayEnding();
        }
    }

    void PlayEnding()
    {
        // Disable player movement
        player.DisableActions();

        // Undertale name selection sound playing
        // Screen gets increasingly white
        // Conclusion screen
        // AN IDEA: The player navigates an endless plane with just water. Credits roll. Skull falls. I am a hopeful romantic.
    }
}
