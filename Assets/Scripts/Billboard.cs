using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        // บังคับให้หา Main Camera โดยอัตโนมัติ
        mainCamera = Camera.main;
    }
    private void LateUpdate()
    {
        if (mainCamera == null) return;
        Vector3 cameraPosition = mainCamera.transform.position; // เก็บตำแหน่งกล้อง
        cameraPosition.y = transform.position.y; //ล็อกแกน Y ให้ตรงกับ object Sprites หมุนเฉพาะแนวนอน (ไม่เอียงขึ้นลงตามมุมกล้อง)
        transform.LookAt(cameraPosition); //สั่งให้ Sprites หันไปหากล้อง
        transform.Rotate(0, 180, 0); //หมุนกลับด้าน 180° เพราะบาง Sprites หันผิดด้าน
    }
}
