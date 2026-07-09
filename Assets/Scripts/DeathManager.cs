using UnityEngine;
using UnityEngine.InputSystem;

// Every scene will have this script to appropriately respawn the player
public class DeathManager : MonoBehaviour
{
    private PlayerController player;
    private AudioSource audioSource;
    public AudioClip deathSound;
    public Transform respawnPosition;
    public InputAction restartAction;
    
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        respawnPosition = transform.Find("Respawn Point");
        restartAction = InputSystem.actions.FindAction("Previous");
    }

    void Update()
    {
        // Begin a countdown for when the player ends up dying

        player.isDead = (player.isGrounded && !player.isInWater);
        bool restart = restartAction.WasPressedThisFrame() || player.hitCount <= 0;

        if (restart)
        {
            RespawnPlayer();
        }

        if (player.isDead && !player.isInvincible)
        {
            player.deathTimer += Time.deltaTime;
            if (player.deathTimer >= player.maxDeathTime)
            {
                // Respawn the player at the appropriate spot upon death     
                // Debug.Log("Respawn position:\t" + respawnPosition.position + "\nPlayer position:\t" + player.transform.position);
                RespawnPlayer();
                
            }
        } else
        {
            player.deathTimer = 0;
        }

           
    }

    void RespawnPlayer()
    {
        player.DisableActions();
        player.TransitionTo(new IdleState(player));
        audioSource.clip = deathSound;
        audioSource.pitch = Random.Range(0.8f, 1.1f);
        audioSource.Play();
        player.transform.position = respawnPosition.position;
        player.EnableActions();
    }
}
