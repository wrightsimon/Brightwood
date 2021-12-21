using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DialogueTrigger))]
public class QuestGiver : NPC 
{
    public bool assignedQuest;
    public bool helped;

    [SerializeField]
    private GameObject questManager;    // FOR DEBUG PURPOSES

    public string questInProgressText = "How goes the favor?";
    public string questCompleteText = "Thanks for the help! Here's a reward.";
    public string questCompletedText = "Thanks for your help earlier.";

    [SerializeField] private string questType;
    private Quest quest;
    private DialogueTrigger dialogueTrigger;

    void Awake() {
        dialogueTrigger = GetComponent<DialogueTrigger>();
        _controller = GetComponent<CreatureController>();
    }

    void Start() {
        questManager = GameObject.Find("QuestManager");
        if (!IsWalkingNPC) {
            _controller.enabled = false;
        }
    }

    public override void Interact() { 
        FindObjectOfType<InputController>().setInteract(false);
        
        if (!assignedQuest && !helped) {
            Debug.Log("Attempting to assign a quest now");
            base.Interact();
            AssignQuest();
        }
        else if (assignedQuest && !helped) {
            Debug.Log("Checking your progress for this quest");
            CheckQuest();
        }
        else {
            Debug.Log("You've already helped this NPC");
            dialogueTrigger.ClearSentences();
            dialogueTrigger.SetSentence(0, questCompletedText);
            base.Interact();
        }
    }

    void AssignQuest() {
        assignedQuest = true;
        Debug.Log("Adding the following quest to the quest manager: " + questType);
        quest = (Quest)questManager.AddComponent(System.Type.GetType(questType));
    }

    void CheckQuest() {
        if (quest.isCompleted) {
            quest.GiveReward();
            helped = true;
            assignedQuest = false;
            dialogueTrigger.ClearSentences();
            dialogueTrigger.SetSentence(0, questCompleteText);
            base.Interact();
        }
        else {
            dialogueTrigger.ClearSentences();
            dialogueTrigger.SetSentence(0, questInProgressText);
            base.Interact();
        }
    }
}
