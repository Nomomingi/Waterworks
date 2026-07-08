using UnityEngine;

public class Level5Manager : MonoBehaviour
{
    public static Level5Manager Instance;

    public int buttonCount = 2;
    public GameObject bigWater;
    public Vector3 startingPos, middlePos, endPos;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        bigWater.transform.position = startingPos;
    }

    public void OnButtonPressed()
    {
        buttonCount--;

        if (buttonCount == 1) bigWater.transform.position = middlePos;
        else if (buttonCount <= 0) bigWater.transform.position = endPos;
    }
}