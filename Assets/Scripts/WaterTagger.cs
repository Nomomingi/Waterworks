using System.Collections.Generic;
using UnityEngine;

// Sets all the tags of the children to "Water" because I'm lazy.
public class WaterTagger : MonoBehaviour
{
    List<GameObject> children = new List<GameObject>();
    private void FillList(Transform parent, string tag, List<GameObject> list)
    {
        foreach (Transform child in parent)
        {
            if (!child.gameObject.CompareTag(tag))
            {
                list.Add(child.gameObject);
            }
            FillList(child, tag, list);
        }
    }

    private void SetGameObjectTag(string tag)
    {
        FillList(transform, tag, children);
        foreach (GameObject gameObject in children)
        {
            gameObject.tag = tag;
        }
    }

    void Start()
    {
        SetGameObjectTag("Water");
    }
}
