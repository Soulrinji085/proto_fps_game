using UnityEngine;
using UnityEngine.Audio;

public class WeaponPickup : Interactable
{
   
    [SerializeField] private GameObject weaponHolder;
    [SerializeField] private GameObject weaponUI; // Drag WeaponHolder จาก Player มาใส่

    protected override void Interact()
    {
        if (weaponHolder != null && weaponUI != null)
        {
            weaponUI.SetActive(true);
            weaponHolder.SetActive(true);
            Destroy(gameObject);

        }
    }
}
