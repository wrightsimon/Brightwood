using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : Interactable
{
    public bool IsWalkingNPC;
    public bool IsTalkingNPC;

    DialogueTrigger _dialogue;

    public override void Interact() {
        Debug.Log("Interacting with NPC");
        FindObjectOfType<InputController>().setInteract(false);
        if (IsTalkingNPC) {
            BeginDialogue();
        }
    }

    // To enter dialogue, check if object in collider is Player, then check if Player is 'interacting'
    void OnTriggerStay(Collider other) {
        if (other.tag == "Player") {
            if (FindObjectOfType<InputController>().getInteractBroadcast()) {
                Interact();
            }
        }
    }

    void BeginDialogue() {
        FindObjectOfType<InputController>().SwitchToUI();
        _dialogue = GetComponent<DialogueTrigger>();
        _dialogue.TriggerDialogue();
    }
}
