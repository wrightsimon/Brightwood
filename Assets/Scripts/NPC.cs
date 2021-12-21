using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : Interactable
{
    [SerializeField]
    public bool IsWalkingNPC = false;
    [SerializeField]
    bool IsTalkingNPC = false;

    DialogueTrigger _dialogue;
    public CreatureController _controller;

    void Awake() {
        _controller = GetComponent<CreatureController>();
    }

    void Start() {
        if (!IsWalkingNPC) {
            _controller.enabled = false;
        }
    }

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
