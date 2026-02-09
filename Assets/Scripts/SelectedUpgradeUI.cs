using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectedUpgradeUI : MonoBehaviour
{
    public Image icon;
    public Text nameText;
    public Text informationText;
    public Text costText;
    public Button buyButton;

    private StatUpgrade currentUpgrade;
    private ShopManager manager;

    public void SetUpgrade(StatUpgrade upgrade, ShopManager shopManager)
    {
        currentUpgrade = upgrade;
        manager = shopManager;

        icon.sprite = upgrade.icon;
        nameText.text = upgrade.upgradeName;
        informationText.text = upgrade.GetInformation();

        if (upgrade.AtMaxLevel())
        {
            costText.text = "MAX";
            buyButton.GetComponent<Image>().enabled = false;
            buyButton.GetComponent<Button>().enabled = false;
        }
        else
        {
            costText.text = upgrade.GetCost().ToString();
            buyButton.GetComponent<Image>().enabled = true;
            buyButton.GetComponent<Button>().enabled = true;
        }

        buyButton.onClick.RemoveAllListeners(); // Avoid stacking listeners
        buyButton.onClick.AddListener(() => TryUpgrade());
    }

    private void TryUpgrade()
    {
        int cost = currentUpgrade.GetCost();
        if (GameVariables.coin >= cost && currentUpgrade.IncreaseLevel())
        {
            GameVariables.AddCoin(-cost);
            GameVariables.ApplyUpgrade(currentUpgrade);
            SetUpgrade(currentUpgrade, manager); // Refresh info

            foreach (StatUpgradeUI ui in manager.activeUpgradeUIs)
            {
                ui.UpdateUI();
            }
        }

    }
}
