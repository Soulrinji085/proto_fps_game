using UnityEngine;

public class GateController : MonoBehaviour
{
    [Header("Gate Settings")]
    public Animator gateClose;

    [Header("Object To Enable")]
    [SerializeField] private GameObject objectToEnable;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gateClose.SetBool("GateClose", true);

            if (objectToEnable != null)
            {
                objectToEnable.SetActive(true);
            }
        }
    }
}
