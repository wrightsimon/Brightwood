using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WolfQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        // Fill the description of the quest
        questName = "Safety First";
        description = "Kill four Wolves.";
        experienceReward = 25;
        
        Debug.Log(questName + " assigned.");

        // Create the quest goals
        goals = new List<Goal>();
        goals.Add(new KillGoal(this, 9, description, false, 0, 4));

        // Initialize all quest goals
        goals.ForEach(goal => goal.Init());
    }
}
