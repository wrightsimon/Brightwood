using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatisticBonus 
{
    public int bonusValue;

    public StatisticBonus(int bonusValue) {
        this.bonusValue = bonusValue;
        Debug.Log("New Stat bonus initiated.");
    }
}
