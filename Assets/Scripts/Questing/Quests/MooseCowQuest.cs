using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MooseCowQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        // Fill the description of the quest
        questName = "Seen But Not Herd";
        description = "Kill one Moose Cow.";
        experienceReward = 25;
        
        Debug.Log(questName + " assigned.");

        // Create the quest goals
        goals = new List<Goal>();
        goals.Add(new KillGoal(this, 7, description, false, 0, 1));

        // Initialize all quest goals
        goals.ForEach(goal => goal.Init());
    }
}
