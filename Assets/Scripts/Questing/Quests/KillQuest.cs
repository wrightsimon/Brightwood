using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillQuest : Quest
{
    // Start is called before the first frame update
    void Start()
    {
        goals.Add(new KillGoal(this, 0, "Kill 1 Deer", false, 0, 1));

        goals.ForEach(goal => goal.Init());
    }
}
