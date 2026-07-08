using UnityEngine;

public class BigWaterLevel3 : MonoBehaviour
{
    public GameObject levelWater;
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            levelWater.GetComponent<BoxCollider>().enabled = false;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            levelWater.GetComponent<BoxCollider>().enabled = true;
        }
    }
}
