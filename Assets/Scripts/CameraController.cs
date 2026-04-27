using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;
    
    [Header("Настройки камеры")]
    public float rotationStep = 90f; 

    void Start()
    {
        offset = transform.position - player.transform.position; 
    }

    void LateUpdate()
    {
        if (player != null)
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
                {
                    RotateCamera(rotationStep); 
                }
                else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
                {
                    RotateCamera(-rotationStep);  
                }
            }

            transform.position = player.transform.position + offset;  
            transform.LookAt(player.transform.position);
        }
    }


    void RotateCamera(float angle)
    {

        Quaternion turnAngle = Quaternion.AngleAxis(angle, Vector3.up);
        offset = turnAngle * offset;
    }
}