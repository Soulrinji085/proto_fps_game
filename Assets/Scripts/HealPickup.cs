using UnityEngine;

public class HealPickup : MonoBehaviour
{
    public AudioClip pickupSound;
    public float volume = 1f;
    public float healAmount = 20f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.RestoreHealth(healAmount);

            if (pickupSound != null)
            {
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
