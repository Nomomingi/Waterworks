using System;
using Unity.VisualScripting;
using UnityEngine;

public class WallDetection : MonoBehaviour
{
    public float sphereRadius = 3.0f;
    public float maxDistance = 10f;
    public float climableDistance = 2.0f;
    public LayerMask hitLayers;
    private Boolean isRayCastHitting;
    private Vector3 playerPosition;
    public RaycastHit hitInfo;
    public GameObject climableSurface; // Will be used further in PlayerController
    public Vector3 hitpoint;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // The starting point and direction
        Vector3 origin = transform.position;
        Vector3 direction = transform.forward;

        // The container to hold the hit data

        // The creation of the sphereCast
        isRayCastHitting = Physics.SphereCast(origin, sphereRadius, direction, out hitInfo, maxDistance, hitLayers);

        // Debug.Log(CalculateDistance());
        
        if (isRayCastHitting)
        {
            //Debug.Log($"Spherecast hit: {hitInfo.transform.name} at {hitInfo.point}");
            AppropriateSurfaceToClimb();
        }
    }

    // Returns the distance between the player and the hitObject
    float CalculateDistance ()
    {
        return Vector3.Distance(transform.position, hitInfo.point);
    }

    // Shows the appropriate wall that the player can climb on.
    public void AppropriateSurfaceToClimb ()
    {
        
        if (CalculateDistance() <= climableDistance)
        {
            // Debug.Log($"Touch: {hitInfo.transform.name}");
            climableSurface = hitInfo.transform.gameObject;
        } 
    }



    void OnDrawGizmosSelected()
    {
        // To see the raycast in the engine
        Gizmos.color = Color.red;

        Vector3 origin = transform.position;
        Vector3 direction = transform.forward;
        Vector3 endPos = origin + direction * maxDistance;

        // Start and end spheres of the sweep
        Gizmos.DrawWireSphere(origin, sphereRadius);
        Gizmos.DrawWireSphere(endPos, sphereRadius);

        // Connect them so you can see the cylinder "tunnel"
        Vector3 right = transform.right * sphereRadius;
        Vector3 up = transform.up * sphereRadius;

        Gizmos.DrawLine(origin + right, endPos + right);
        Gizmos.DrawLine(origin - right, endPos - right);
        Gizmos.DrawLine(origin + up, endPos + up);
        Gizmos.DrawLine(origin - up, endPos - up);
    }
}
