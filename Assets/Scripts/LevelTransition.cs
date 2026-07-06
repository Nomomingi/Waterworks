using UnityEngine;
using UnityEngine.SceneManagement;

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

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(nextLevelSceneName);
        }
    }
}