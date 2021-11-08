using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        questName = "Ultimate Slayer";
        description = "Kill a bunch of stuff.";
        experienceReward = 100;

        goals.Add(new KillGoal(this, 0, "Kill 5 Slimes", false, 0, 5));
        goals.Add(new KillGoal(this, 1, "Kill 2 Vampires", false, 0, 2));

        goals.ForEach(goal => goal.Init());
    }
}
