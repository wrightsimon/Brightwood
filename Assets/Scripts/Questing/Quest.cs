using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Quest : MonoBehaviour
{
    public List<Goal> goals;
    public string questName;
    public string description;
    public int experienceReward;
    public Item itemReward;
    public bool isCompleted;

    public void CheckGoals() {
        isCompleted = goals.All(g => g.completed);
    }

    public void GiveReward() {
        if (itemReward != null) {
            InventoryController.instance.GiveItem(itemReward);
        }
        // TODO give experience
    }
}
