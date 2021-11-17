using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats
{
    public List<BaseStatistic> statistics = new List<BaseStatistic>();

    public CharacterStats(int power, int toughness, int agility) {
        statistics = new List<BaseStatistic>() { 
            new BaseStatistic(BaseStatistic.BaseStatisticType.power, power, "Power", "This character's power"),
            new BaseStatistic(BaseStatistic.BaseStatisticType.toughness, toughness, "Toughness", "This character's toughness"),
            new BaseStatistic(BaseStatistic.BaseStatisticType.agility, agility, "Agility", "This character's agility.")
        };
    }

    public BaseStatistic GetStatistic(BaseStatistic.BaseStatisticType stat) {
        return this.statistics.Find(x => x.statisticType == stat);
    }

    public void AddStatisticBonus(List<BaseStatistic> statBonuses) {
        Debug.Log("Beginning foreach loop!");
        foreach(BaseStatistic statBonus in statBonuses) {
            Debug.Log("Attempting to add "+ statBonus.statName + " to Lander");
            GetStatistic(statBonus.statisticType).AddStatBonus(new StatisticBonus(statBonus.baseValue));
        }
    }

    public void RemoveStatisticBonus(List<BaseStatistic> statBonuses) { 
        foreach(BaseStatistic statBonus in statBonuses) {
            GetStatistic(statBonus.statisticType).RemoveStatBonus(new StatisticBonus(statBonus.baseValue));
        }
    }
}
