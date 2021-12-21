using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HareQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        // Fill the description of the quest
        questName = "Dumb Luck";
        description = "Collect one Rabbit's Foot";
        experienceReward = 25;
        
        Debug.Log(questName + " assigned.");

        // Create the quest goals
        goals = new List<Goal>();
        goals.Add(new CollectionGoal(this, "rabbitsfoot", description, false, 0, 1));

        // Initialize all quest goals
        goals.ForEach(goal => goal.Init());
    }
}
