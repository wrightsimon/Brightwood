using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerConsumableController : MonoBehaviour
{
    CharacterStats stats;

    void Start() {
        stats = GetComponent<Player>().characterStats;
    }

    public void ConsumeItem(Item item) {
        GameObject itemToConsume = Instantiate(Resources.Load<GameObject>("Consumables/" + item.objectSlug));
        if (item.itemModifier) {
            itemToConsume.GetComponent<IConsumable>().Consume(stats);
        } else {
            itemToConsume.GetComponent<IConsumable>().Consume();
        }
    }
}
