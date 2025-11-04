using UnityEngine.Events;
using UnityEngine;

public class InteractionEvent : MonoBehaviour
{
    public UnityEvent OnInteract;
    // สร้าง UnityEvent แบบ public ให้ลากไปใส่ใน Inspector ได้
    // เวลา PlayerInteract เรียก BaseInteract()
}
