using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectionGoal : Goal {
    public string itemID;

    public CollectionGoal(Quest quest, string itemID, string description, bool isCompleted, int currentAmount, int requiredAmount) {
        this.quest = quest;
        this.itemID = itemID;
        this.description = description;
        this.completed = isCompleted;
        this.currentAmount = currentAmount;
        this.requiredAmount = requiredAmount;
    }

    public override void Init() {
        base.Init();
        UIEventHandler.OnItemAddedToInventory += ItemPickedUp;
    }

    void ItemPickedUp(Item item) {
        if (item.objectSlug == this.itemID) {
            Debug.Log("Detected item picked up: " + itemID);
            this.currentAmount++;
            Evaluate();
        }
    }
}