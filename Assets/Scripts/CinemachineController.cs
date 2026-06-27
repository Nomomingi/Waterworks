using System.Xml.Serialization;
using Unity.Burst.Intrinsics;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

public class CinemachineController : MonoBehaviour
{

    private CinemachineInputAxisController axisController;
    public float cameraSpeedX = 5;
    public float cameraSpeedY = 5;
    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        axisController = GetComponent<CinemachineInputAxisController>();
        if (axisController == null)
        {
            Debug.LogError("No Axis Controller found!!!");
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        axisController.GetController("Look Orbit X").Input.Gain = -cameraSpeedX;
        axisController.GetController("Look Orbit Y").Input.Gain = cameraSpeedY;
    }
}
