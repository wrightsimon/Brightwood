using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DialogueTrigger))]
public class QuestGiver : NPC 
{
    bool assignedQuest;
    bool helped;

    [SerializeField]
    private GameObject questManager;    // FOR DEBUG PURPOSES

    public string questInProgressText = "How goes the favor?";
    public string questCompleteText = "Thanks for the help! Here's a reward.";
    public string questCompletedText = "Thanks for your help earlier.";

    private Quest quest;
    private DialogueTrigger dialogue;

    void Awake() {
        dialogue = GetComponent<DialogueTrigger>();
    }

    void Start() {
        questManager = GameObject.Find("QuestManager");
        quest = GetComponent<Quest>();
    }

    void FindQuest() {
        if (GetComponent<KillQuest>() != null) {
            quest = GetComponent<KillQuest>();
        }
    }

    public override void Interact() { 
        base.Interact();

        if (!assignedQuest && !helped) {
            base.Interact();
            AssignQuest();
        }
        else if (assignedQuest && !helped) {
            CheckQuest();
        }
        else {
            dialogue.ClearSentences();
            dialogue.SetSentence(1, questCompletedText);
        }
    }

    void AssignQuest() {
        assignedQuest = true;
    }

    void CheckQuest() {
        if (quest.isCompleted) {
            quest.GiveReward();
            helped = true;
            assignedQuest = false;
            dialogue.ClearSentences();
            dialogue.SetSentence(1, questCompleteText);
        }
        else {
            dialogue.ClearSentences();
            dialogue.SetSentence(1, questInProgressText);
        }
    }
}
