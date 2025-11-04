using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Transform playerBody;

    float xRotation = 0f; //ป้องกันไม่ให้กล้องหมุนเกิน 360°
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); //จำกัดมุมหมุนกล้องไม่ให้เกิน 90 องศา
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f); //หมุนได้เนียน
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
