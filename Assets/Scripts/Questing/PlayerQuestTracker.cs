using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerQuestTracker : MonoBehaviour
{
    public List<BrackeysQuest> quests;

    public void ProgressQuest() {
        foreach (BrackeysQuest quest in quests) {
            if (quest.isActive) {
                //check if the action completed is part of the quest
                //increase currentAmount
            }
        }
    }
}
