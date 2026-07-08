using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Mathematics;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class LevelTransition : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private SceneAsset nextLevelAsset;
    private void OnValidate()
    {
        if (nextLevelAsset != null)
        {
            nextLevelSceneName = nextLevelAsset.name;
        }
    }
#endif

    [HideInInspector] public string nextLevelSceneName;
    public Vector3 desiredPosition; // Puts the player at the desired position upon entering the level.
    public Vector3 desiredRotation; // Ditto, but for the rotation of the player.

    // Survives the scene swap
    private static Vector3 pendingPosition;
    private static Vector3 pendingRotation;
    private static bool hasPendingPosition;
    private static bool hasPendingRotation;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            pendingPosition = desiredPosition;
            pendingRotation = desiredRotation;
            hasPendingPosition = true;
            hasPendingRotation = true;

            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.LoadScene(nextLevelSceneName);
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // only fire once

        if (hasPendingPosition && hasPendingRotation)
        {
            GameObject player = GameObject.Find("Player (Extended)");
            if (player != null)
            {
                player.transform.position = pendingPosition;
                player.transform.rotation = quaternion.Euler(pendingRotation);
            }
            hasPendingPosition = false;
            hasPendingRotation = false;
        }
    }
}