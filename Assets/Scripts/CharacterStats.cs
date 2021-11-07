using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public List<BaseStatistic> statistics = new List<BaseStatistic>();

    void Start() {
        statistics.Add(new BaseStatistic(4, "Power", "Your power level."));
    }

    public void AddStatisticBonus(List<BaseStatistic> statBonuses) {
        foreach(BaseStatistic statBonus in statBonuses) {
            statistics.Find(x => x.statName == statBonus.statName).AddStatBonus(new StatisticBonus(statBonus.baseValue));
        }
    }

    public void RemoveStatisticBonus(List<BaseStatistic> statBonuses) {
        foreach(BaseStatistic statBonus in statBonuses) {
            statistics.Find(x => x.statName == statBonus.statName).RemoveStatBonus(new StatisticBonus(statBonus.baseValue));
        }
    }
}
