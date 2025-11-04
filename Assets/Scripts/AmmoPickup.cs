using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int ammoAmount = 10;
    public AudioClip pickupSound;
    public float volume = 1f;

    private void OnTriggerEnter(Collider other)
    {
        Gun gun = other.GetComponentInChildren<Gun>();

        if (gun != null)
        {
            gun.AddAmmo(ammoAmount);

            if (pickupSound != null)
            {
                //หาว่ามี AudioSource ใน Player มั้ย
                AudioSource audioSource = other.GetComponent<AudioSource>();
                if (audioSource != null)
                {
                    audioSource.PlayOneShot(pickupSound, volume);
                }
            }

            DestroyPickup();
        }
    }

    void DestroyPickup()
    {
        Destroy(gameObject);
    }
}
