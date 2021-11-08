using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DialogueTrigger))]
public class QuestGiver : NPC 
{
    bool assignedQuest;
    bool helped;

    [SerializeField]
    private GameObject questManager;
    [SerializeField]
    private string questType;

    public string questInProgressText = "How goes the favor?";
    public string questCompleteText = "Thanks for the help! Here's a reward.";
    public string questCompletedText = "Thanks for your help earlier.";

    private Quest quest;
    private DialogueTrigger dialogue;

    void Awake() {
        dialogue = GetComponent<DialogueTrigger>();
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
        questManager = GameObject.Find("Quest Manager");    //TODO fix this.
        quest = (Quest)questManager.AddComponent(System.Type.GetType(questType));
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
