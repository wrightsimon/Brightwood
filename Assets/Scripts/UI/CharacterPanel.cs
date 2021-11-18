using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image levelFill;
    [SerializeField] private Player player;

    // Attributes
    private List<TextMeshProUGUI> playerAttributeTexts = new List<TextMeshProUGUI>();
    [SerializeField] private TextMeshProUGUI playerAttributePrefab;
    [SerializeField] private Transform playerAttributePanel;

    // Start is called before the first frame update
    void Start()
    {
        UIEventHandler.OnPlayerStatsChanged += UpdateAttributes;
        UIEventHandler.OnItemEquipped += EquipWeapon;
        UIEventHandler.OnPlayerLevelChanged += UpdateLevel;
        InitializeAttributes();
    }

    void UpdateLevel() {
        Debug.Log("The player's level changed!");
        this.levelText.text = player.playerLevel.level.ToString();
        this.levelFill.fillAmount = (float)player.playerLevel.currentExperience / (float)player.playerLevel.requiredExperience;
    }

    void InitializeAttributes() {
        for (int i = 0; i < player.characterStats.statistics.Count; i++) {
            playerAttributeTexts.Add(Instantiate(playerAttributePrefab));
            playerAttributeTexts[i].transform.SetParent(playerAttributePanel);
        }
        UpdateAttributes();
    }

    void UpdateAttributes() {
        for (int i = 0; i < player.characterStats.statistics.Count; i++) {
            playerAttributeTexts[i].text = player.characterStats.statistics[i].statName + ": " + player.characterStats.statistics[i].GetFinalStatValue().ToString();
        }
    }

    void EquipWeapon(Item item) {
        
    }
}
