using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : Interactable
{
    public Item ItemDrop {get; set;} 
    public override void Interact() {
        InventoryController.instance.GiveItem(ItemDrop);
        FindObjectOfType<InputController>().setInteract(false);
        Destroy(gameObject);
    }

    void OnTriggerStay(Collider other) {
        if (other.tag == "Player") {
            if (FindObjectOfType<InputController>().getInteractBroadcast()) {
                Interact();
            }
        }
    }
}
