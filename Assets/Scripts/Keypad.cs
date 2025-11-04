using UnityEngine;

public class Keypad : Interactable
{

    protected override void Interact()
    {
        Debug.Log("Interacting with"+ gameObject.name);
    }
}

