using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWeapon
{
    List<BaseStatistic> stats { get; set; }

    void Attack();
    void SpecialAttack();
}
