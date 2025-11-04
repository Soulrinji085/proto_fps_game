using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public Camera cam;
    
    [SerializeField]
    private float interactRange = 3f; // ระยะที่ Player สามารถกด E โต้ตอบได้

    [SerializeField]
    private LayerMask mask; // ป้องกันไม่ให้ Ray ยิงไปโดนวัตถุที่ไม่เกี่ยว
    private PlayerUI playerUI; // อ้างอิงไปยัง PlayerUI script UI ที่เอาไว้แสดงข้อความเมื่อสามารถโต้ตอบได้

    void Start()
    {
        playerUI = GetComponent<PlayerUI>();
    }
    
    void Update()
    {
        playerUI.UpdateText(string.Empty);
        Ray ray = new Ray(cam.transform.position, cam.transform.forward); //ยิง Ray ออกมาจากตำแหน่งของกล้องไปข้างหน้าทิศที่ Player มอง
        Debug.DrawRay(ray.origin, ray.direction * interactRange, Color.red);

        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo, interactRange, mask))
        { 
            if (hitInfo.collider.GetComponent<Interactable>() != null) // ตรวจสอบว่าวัตถุที่ชน มี Component "Interactable" อยู่บ่
            {

                Interactable interactable = hitInfo.collider.GetComponent<Interactable>(); //ดึงข้อความ promptMessage จาก Interactable
                playerUI.UpdateText(interactable.promptMessage);
                if (Input.GetKeyDown(KeyCode.E)) //ถ้าผู้เล่นกดปุ่ม E ให้เรียก BaseInteract()
                { 
                    interactable.BaseInteract();
                }
            }
        }
    }
}
