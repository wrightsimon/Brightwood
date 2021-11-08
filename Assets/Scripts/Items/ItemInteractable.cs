using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInteractable : Interactable
{
    public override void Interact() {
        Debug.Log("Interacting with Item!");
    }
}
