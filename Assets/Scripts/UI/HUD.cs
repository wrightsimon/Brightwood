using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText, levelText;
    [SerializeField] private Image healthFill, levelFill;
    [SerializeField] private Player player;
    [SerializeField] private Image weaponIcon;

    void Start() {
        //Subscribe to events
        UIEventHandler.OnPlayerHealthChanged += UpdateHealth;
        UIEventHandler.OnPlayerLevelChanged += UpdateLevel;
        UIEventHandler.OnItemEquipped += UpdateEquippedWeapon;
    }

    void UpdateHealth(int currentHealth, int maxHealth) {
        this.healthText.text = currentHealth.ToString();
        this.healthFill.fillAmount = (float)currentHealth / (float)maxHealth;
    }

    void UpdateLevel() {
        Debug.Log("The player's level changed! It is now level " + player.playerLevel.level.ToString());
        levelText.text = player.playerLevel.level.ToString();
        levelFill.fillAmount = (float)player.playerLevel.currentExperience / (float)player.playerLevel.requiredExperience;
    }

    void UpdateEquippedWeapon(Item item) {
        weaponIcon.sprite = Resources.Load<Sprite>("UI/Icons/Items/" + item.objectSlug);
    }
}
