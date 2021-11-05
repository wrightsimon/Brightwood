using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BrackeysQuestGiver : MonoBehaviour
{
    public BrackeysQuest quest;
    public PlayerQuestTracker player;
    public GameObject questWindow;
    public Text titleText;
    public Text descriptionText;
    public Text experienceText;
    public Text goldText;

    public void OpenQuestWindow() {
        questWindow.SetActive(true);

        titleText.text = quest.title;
        descriptionText.text = quest.description;
        experienceText.text = quest.experienceReward.ToString();
        goldText.text = quest.goldReward.ToString();
    }

    public void AcceptQuest() {
        questWindow.SetActive(false);
        quest.isActive = true;
        player.quests.Add(quest);
    }
}
