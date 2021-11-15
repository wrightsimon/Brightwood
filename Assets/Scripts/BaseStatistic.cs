using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseStatistic
{
    public enum BaseStatisticType{ power, toughness, agility }

    public BaseStatisticType statisticType;
    public int baseValue;
    int finalValue;
    public string statName;
    public string statDescription;
    List<StatisticBonus> statBonuses;


    public BaseStatistic(BaseStatisticType statisticType, int baseValue, string statName, string statDescription) {
        this.statBonuses = new List<StatisticBonus>();
        this.statisticType = statisticType;
        this.baseValue = baseValue;
        this.statName = statName;
        this.statDescription = statDescription;
    }

<<<<<<< HEAD
=======
    [Newtonsoft.Json.JsonConstructor]
    public BaseStatistic(int baseValue, string statName) {
        this.statBonuses = new List<StatisticBonus>();
        this.baseValue = baseValue;
        this.statName = statName;
    }

>>>>>>> new
    public void AddStatBonus(StatisticBonus statBonus) {
        this.statBonuses.Add(statBonus);
    }

    public void RemoveStatBonus(StatisticBonus statBonus) {
        this.statBonuses.Remove(statBonuses.Find(x=> x.bonusValue == statBonus.bonusValue));
    }

    public int GetFinalStatValue() {
        finalValue = baseValue;
        foreach (StatisticBonus statBonus in statBonuses) {
            finalValue += statBonus.bonusValue;
        }
        
        return finalValue;
    }
}
