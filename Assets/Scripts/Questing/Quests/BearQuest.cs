using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BearQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        // Fill the description of the quest
        questName = "Bear-y Nice";
        description = "Kill 1 Bear.";
        experienceReward = 25;
        
        Debug.Log(questName + " assigned.");

        // Create the quest goals
        goals = new List<Goal>();
        goals.Add(new KillGoal(this, 0, description, false, 0, 1));

        // Initialize all quest goals
        goals.ForEach(goal => goal.Init());
    }
}
