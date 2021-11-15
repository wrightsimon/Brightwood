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
    }

    // To enter dialogue, check if object in collider is Player, then check if Player is 'interacting'
    void OnTriggerStay(Collider other) {
        if (other.tag == "Player" && IsTalkingNPC == true) {
<<<<<<< HEAD
            if (FindObjectOfType<PlayerController>().getInteractBroadcast()) {
=======
            if (FindObjectOfType<InputController>().getInteractBroadcast()) {
>>>>>>> new
                BeginDialogue();
            }
        }
    }

    void BeginDialogue() {
<<<<<<< HEAD
        FindObjectOfType<PlayerController>().setInteract(false);
=======
        FindObjectOfType<InputController>().setInteract(false);
        FindObjectOfType<InputController>().SwitchToUI();
>>>>>>> new
        _dialogue = GetComponent<DialogueTrigger>();
        _dialogue.TriggerDialogue();
    }
}
