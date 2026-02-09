using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static bool first = false;
    public List<StatUpgrade> allUpgrades;
    public List<StatUpgradeUI> activeUpgradeUIs;
    public GameObject upgradeUIPrefab;      // Top row entry prefab
    public Transform upgradesContainer1;     // Top row container
    public Transform upgradesContainer2;     // Top row container
    public SelectedUpgradeUI selectedUI;    // Bottom panel

    void Start()
    {
        int j = 0;
        
        foreach (StatUpgrade upgrade in allUpgrades)
        {
            GameObject uiObj;
            if (j < allUpgrades.Count / 2)
                uiObj = Instantiate(upgradeUIPrefab, upgradesContainer1, false);
            else
                uiObj = Instantiate(upgradeUIPrefab, upgradesContainer2, false);

            StatUpgradeUI ui = uiObj.GetComponent<StatUpgradeUI>();

            StatUpgrade clonedUpgrade = Instantiate(upgrade);

            if (GameVariables.currentLevels.ContainsKey(clonedUpgrade.statType)) 
                clonedUpgrade.SetLevel(GameVariables.currentLevels[clonedUpgrade.statType]);
            
            ui.Initialize(clonedUpgrade, this);
            ui.UpdateUI();
            activeUpgradeUIs.Add(ui);
            int valueToAdd = (int) clonedUpgrade.incrementAmount;
            if (!GameVariables.enchanetmentsApplied)
            {

                for (int i = 0; i < clonedUpgrade.GetLevel(); i++)
                {
                    switch (clonedUpgrade.statType)
                    {
                        case StatType.Health:
                            GameVariables.maxPlayerHealth += GameVariables.maxPlayerHealth * valueToAdd / 100;
                            HeroKnight.AdjustHealth();
                            break;
                        case StatType.Strength:
                            GameVariables.attackDamage += GameVariables.attackDamage * valueToAdd / 100;
                            break;
                        case StatType.Luck:
                            GameVariables.luck += GameVariables.luck * valueToAdd / 100;
                            break;
                        case StatType.PotionUpgrade:
                            GameVariables.potionDuration += valueToAdd;
                            break;
                        case StatType.Curse:
                            GameVariables.extraBanditPower += valueToAdd / 100.0;
                            PrefabSpawner.cooldownRateDeduction += 0.07f;
                            break;
                        case StatType.HealthRegen:
                            GameVariables.healthRegen += clonedUpgrade.incrementAmount;
                            break;
                    }
                }
            }
                
            j++;

            }

        GameVariables.enchanetmentsApplied = true;
        first = true;
        if (allUpgrades.Count > 0)
            ShowSelectedUpgrade(allUpgrades[0]);
    }

    public void ShowSelectedUpgrade(StatUpgrade upgrade)
    {
        selectedUI.SetUpgrade(upgrade, this);
    }
}

