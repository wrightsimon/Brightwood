using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StagQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        // Fill the description of the quest
        questName = "Handling Things";
        description = "Collect one pair of Stag antlers.";
        experienceReward = 25;
        
        Debug.Log(questName + " assigned.");

        // Create the quest goals
        goals = new List<Goal>();
        goals.Add(new CollectionGoal(this, "stag_antlers", description, false, 0, 1));

        // Initialize all quest goals
        goals.ForEach(goal => goal.Init());
    }
}
