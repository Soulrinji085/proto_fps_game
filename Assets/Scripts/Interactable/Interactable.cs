using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public bool useEvent;
    [SerializeField]
    public string promptMessage;

    //ทำให้เป็น virtual เพื่อให้ class ลูกสามารถ override ได้
    public virtual string Onlook() // ถูกเรียกเมื่อ Player "มอง" Object
    {
        return promptMessage;
    }

    public void BaseInteract() 
    {
        if (useEvent)
            GetComponent<InteractionEvent>().OnInteract.Invoke();
            //useEvent = true จะไปหา Component ที่ชื่อ InteractionEvent บน GameObject เดียวกัน

        Interact(); //เรียกใช้ Interact() ที่จะให้ class ลูกมาเขียนรายละเอียดเอง
    }

    protected virtual void Interact()
    {
        //ฟังก์ชันว่างๆ ให้ class ลูก override เอง 
    }

}
