using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DropTable 
{
    public List<LootDrop> lootDrops;

    public Item GetDrop() {
        int roll = Random.Range(0, 100);
        int weightSum = 0;

        foreach(LootDrop drop in lootDrops) {
            weightSum += drop.weight;
            if (roll < weightSum) {
                return ItemDatabase.Instance.GetItem(drop.itemSlug);
            }
        }
        return null;
    }
}

[System.Serializable]
public class LootDrop 
{
    public string itemSlug;
    public int weight;

    public LootDrop(string itemSlug, int weight) {
        this.itemSlug = itemSlug;
        this.weight = weight;
    }
}