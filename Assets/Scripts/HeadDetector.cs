using System;
using UnityEngine;

// The purpose of this script is to be attached to a newly made "newHead" Game Object.
// This is to ensure that the collision detection for it is accurate.
public class HeadDetector : MonoBehaviour
{
    public GameObject newHead;
    public GameObject player;
    public Boolean validPositionFound = false;
    public Vector3 contactPoint; // The coords of where the thing hit in the first place.

    public void Start()
    {
        player = GameObject.Find("Player"); // The king of bad coding practises... is me.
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
        Vector3 pos = contactPoint;
        player.transform.position = pos;
    }
}
