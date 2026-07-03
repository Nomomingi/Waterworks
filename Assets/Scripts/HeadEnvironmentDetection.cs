using System;
using UnityEngine;

public class HeadEnvironmentDetection : MonoBehaviour
{
    private PlayerController playerController;
    public GameObject newHead;
    public Collider newHeadCollider; 
    public float sphereRadius = 3.0f;
    public LayerMask hitLayers;
    public RaycastHit hitInfo; // Still used to store the teleport point
    public bool isThrown = false;
    public float spawnOffset = 1;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
    }



    void Update()
    {
        
    }

    void TeleportPlayer(float offset)
    {
        Vector3 pos = hitInfo.point + hitInfo.normal * offset;
        transform.position = pos;
        Destroy(newHead);
    }

}