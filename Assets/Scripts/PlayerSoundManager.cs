using UnityEngine;

public class PlayerOneShotSoundsManager : MonoBehaviour
{
    public PlayerController player; // For access of states. 
    private AudioSource audioSource;

    [Space]
    [Header("One Shots")]
    public AudioClip jumpSound;
    public AudioClip landedSound;
    public AudioClip skullLeavingSound;
    public AudioClip skullSuccessfulLandSound;
    public AudioClip skullHitSound;

    [Space]
    [Header("Continuous")]
    public AudioClip skullFlyingSound;
    public AudioClip movingSound;
    public AudioClip descentSound;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
      // if (player.isJumping) audioSource.PlayOneShot(jumpSound);
      // if (player.isMoving) { if (audioSource.isPlaying == false) {audioSource.clip = movingSound; audioSource.Play();} }

      if (player._currentState.GetType() == typeof(JumpState))
        {
             Debug.Log("Jump branch reached");
            audioSource.PlayOneShot(jumpSound);
        }
    else if (player._currentState.GetType() == typeof(MoveState))
        {
            if (audioSource.isPlaying == false) {audioSource.clip = movingSound; audioSource.Play();}
        }
        else
        {
            audioSource.Stop();
        }

    }

}
