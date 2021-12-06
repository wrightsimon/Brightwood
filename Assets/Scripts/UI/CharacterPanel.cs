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

    // Equipped Weapon
    [SerializeField] private Sprite defaultWeaponSprite;
    private PlayerWeaponController playerWeaponController;
    [SerializeField] private TextMeshProUGUI weaponStatPrefab;
    [SerializeField] private Transform weaponStatPanel;
    [SerializeField] private TextMeshProUGUI weaponNameText;
    [SerializeField] private Image weaponIcon;
    private List<TextMeshProUGUI> weaponStatTexts = new List<TextMeshProUGUI>();

    // Start is called before the first frame update
    void Start()
    {
        playerWeaponController = player.GetComponent<PlayerWeaponController>();
        UIEventHandler.OnPlayerStatsChanged += UpdateAttributes;
        UIEventHandler.OnItemEquipped += UpdateEquippedWeapon;
        UIEventHandler.OnPlayerLevelChanged += UpdateLevel;
        InitializeAttributes();
    }

    void UpdateLevel() {
        Debug.Log("The player's level changed! It is now level " + player.playerLevel.level.ToString());
        levelText.text = player.playerLevel.level.ToString();
        levelFill.fillAmount = (float)player.playerLevel.currentExperience / (float)player.playerLevel.requiredExperience;
    }

    void InitializeAttributes() {
        for (int i = 0; i < player.characterStats.statistics.Count; i++) {
            playerAttributeTexts.Add(Instantiate(playerAttributePrefab));
            playerAttributeTexts[i].transform.SetParent(playerAttributePanel, false);
        }
        UpdateAttributes();
    }

    void UpdateAttributes() {
        for (int i = 0; i < player.characterStats.statistics.Count; i++) {
            playerAttributeTexts[i].text = player.characterStats.statistics[i].statName + ": " + player.characterStats.statistics[i].GetFinalStatValue().ToString();
        }
    }

    void UpdateEquippedWeapon(Item item) {
        RemoveAttributeTexts();
        weaponIcon.sprite = Resources.Load<Sprite>("UI/Icons/Items/" + item.objectSlug);
        weaponNameText.text = item.name;

        for (int i = 0; i < item.statistics.Count; i++) {
            weaponStatTexts.Add(Instantiate(weaponStatPrefab, weaponStatPanel));
            //weaponStatTexts[i].transform.SetParent(weaponStatPanel);
            weaponStatTexts[i].text = item.statistics[i].statName + ": " + item.statistics[i].GetFinalStatValue().ToString();
        }
    }

    public void UnequipWeapon() {
        weaponNameText.text = "Unarmed";
        weaponIcon.sprite = defaultWeaponSprite;
        RemoveAttributeTexts();
        playerWeaponController.UnequipWeapon();
    }

    void RemoveAttributeTexts() {
        for (int i = weaponStatTexts.Count-1; i >= 0; i--) {
            TextMeshProUGUI last = weaponStatTexts[i];
            Debug.Log("Removing: " + last.ToString());
            weaponStatTexts.Remove(last);
            Destroy(last.gameObject);
        }
    }
}
