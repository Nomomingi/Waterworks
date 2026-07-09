using System;
using Unity.VisualScripting;
using UnityEngine;

// The purpose of this script is to be attached to a newly made "newHead" Game Object.
// This is to ensure that the collision detection for it is accurate.
public class HeadDetector : MonoBehaviour
{
    public GameObject newHead;
    public PlayerController player;
    public Boolean validPositionFound = false;
    public Vector3 contactPoint; // The coords of where the thing hit in the first place.

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
        {
            player.hitCount --;
            AudioSource.PlayClipAtPoint(player.skullHitSound, player.newHead.transform.position, 1);
        } else 
        if (collision.gameObject.CompareTag("Water"))
        { 
            AudioSource.PlayClipAtPoint(player.skullSuccessfulLandSound, player.cameraObject.transform.position, 2);
            contactPoint = collision.collider.ClosestPoint(transform.position);
            validPositionFound = true;
            TeleportPlayer(1);
            Debug.DrawRay(contactPoint, Vector3.up, Color.red, 2f);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            contactPoint = other.ClosestPoint(transform.position);
            validPositionFound = true;
            TeleportPlayer(1);
            Debug.DrawRay(contactPoint, Vector3.up, Color.red, 2f);
        }
    }

    void TeleportPlayer(float offset)
    {
        Vector3 pos = new Vector3(contactPoint.x, contactPoint.y + offset, contactPoint.z);
        player.transform.position = pos;
    }

    public void PlayOneShot(AudioClip clip, float minPitch, float maxPitch, float volume)
        {
            player.audioSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
            player.audioSource.volume = volume;
            player.audioSource.PlayOneShot(clip);
        }
}
