using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        // Fill the description of the quest
        Debug.Log("Butcher's cuts assigned.");
        questName = "Butcher's Cuts";
        description = "Kill one deer.";
        experienceReward = 25;

        // Create the quest goals
        goals = new List<Goal>();
        goals.Add(new KillGoal(this, 0, "Kill 1 Deer", false, 0, 1));

        // Initialize all quest goals
        goals.ForEach(goal => goal.Init());
    }
}
