using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoxQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        // Fill the description of the quest
        questName = "A Tail of Cunning";
        description = "Collect one Fox Tail.";
        experienceReward = 25;
        
        Debug.Log(questName + " assigned.");

        // Create the quest goals
        goals = new List<Goal>();
        goals.Add(new CollectionGoal(this, "foxtail", description, false, 0, 1));

        // Initialize all quest goals
        goals.ForEach(goal => goal.Init());
    }
}
