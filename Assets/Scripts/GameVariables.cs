using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameVariables : MonoBehaviour
{
    public static GameVariables Instance { get; private set; }

    //Statistics
    [HideInInspector] public static bool enchanetmentsApplied = false;
    public static float totalTimeLived = 0f;
    public static float bestTime = 0f;
    public static int totalLightBanditsKilled = 0;
    public static int totalHeavyBanditsKilled = 0;
    public static int totalPotionsConsumed = 0;
    public static int totalEnemiesKilled = 0;
    public static int bestScore = 0;
    public static float potionDuration = 5f;
    //Player variables
    public static int coin = 0;
    public static int maxPlayerHealth = 100;
    public static int attackDamage = 20;
    public static double healthRegen = 0;
    [Range(0, 1)] public static double luck = 0.10;

    [Range(0, 1)] public static double extraBanditPower = 0;

    [SerializeField] Text totalBanditsKilledText;
    [SerializeField] Text totalHeavyBanditsKilledText;
    [SerializeField] Text totalLightBanditsKilledText;
    [SerializeField] Text bestScoreText;
    [SerializeField] Text totalTimeLivedText;
    [SerializeField] Text bestTimeText;
    [SerializeField] Text totalPotionsConsumedText;
    [SerializeField] Text coinText;

    [SerializeField] Text maxPlayerHealthText;
    [SerializeField] Text attackDamageText;
    [SerializeField] Text healthRegenText;
    [SerializeField] Text luckText;
    [SerializeField] Text extraBanditPowerText;
    [SerializeField] Text potionDurationText;

    private static bool firstOpen = false;
    public static Dictionary<StatType, int> currentLevels = new Dictionary<StatType, int>(); // Track upgrade levels
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

    }

    private void Start()
    {
        if (!firstOpen)
            try
            {
                Load();
                //ResetGame();
            }
            catch(Exception e)
            {
                print(e.StackTrace);
            }

        if (coinText != null)
            coinText.text = coin + "";
        UpdateUI();
    }

    void ResetGame()
    {
        coin = 0;
        totalTimeLived = 0f;
        bestTime = 0f;
        totalLightBanditsKilled = 0;
        totalHeavyBanditsKilled = 0;
        totalPotionsConsumed = 0;
        totalEnemiesKilled = 0;
        bestScore = 0;

        currentLevels[StatType.Health] = 0;
        currentLevels[StatType.Strength] = 0;
        currentLevels[StatType.Luck] = 0;
        currentLevels[StatType.PotionUpgrade] = 0;
        currentLevels[StatType.Curse] = 0;
        currentLevels[StatType.HealthRegen] = 0;

    }
    public void Load()
    {
        GameData data = SaveSystem.LoadPlayer();
        coin = data.coin;
        totalTimeLived = data.totalTimeLived;
        bestTime = data.bestTime;
        totalLightBanditsKilled = data.totalLightBanditsKilled;
        totalHeavyBanditsKilled = data.totalHeavyBanditsKilled;
        totalPotionsConsumed = data.totalPotionsConsumed;
        totalEnemiesKilled = data.totalEnemiesKilled;
        bestScore = data.bestScore;

        currentLevels[StatType.Health] = data.healthLevel;

        currentLevels[StatType.Strength] = data.strengthLevel;

        currentLevels[StatType.Luck] = data.luckLevel;

        currentLevels[StatType.PotionUpgrade] = data.potionUpgradeLevel;

        currentLevels[StatType.Curse] = data.curseLevel;

        currentLevels[StatType.HealthRegen] = data.healthRegenLevel;

        firstOpen = true;
    }
    

    public static void ApplyUpgrade(StatUpgrade upgrade)
    {
        if (!currentLevels.ContainsKey(upgrade.statType))
            currentLevels[upgrade.statType] = 0;

        int level = currentLevels[upgrade.statType];
        if (level >= upgrade.maxLevel)
            return;

        int valueToAdd = (int) upgrade.incrementAmount;
        switch (upgrade.statType)
        {
            case StatType.Health:
                maxPlayerHealth += maxPlayerHealth * valueToAdd / 100;
                HeroKnight.AdjustHealth();
                break;
            case StatType.Strength:
                attackDamage += attackDamage * valueToAdd / 100;
                break;
            case StatType.Luck:
                luck += luck * valueToAdd / 100;
                break;
            case StatType.PotionUpgrade:
                potionDuration += valueToAdd;
                break;
            case StatType.Curse:
                extraBanditPower += (double)  valueToAdd / 100.0;
                PrefabSpawner.cooldownRateDeduction += 0.07f;
                break;
            case StatType.HealthRegen:
                healthRegen += upgrade.incrementAmount;
                break;
        }

        currentLevels[upgrade.statType]++;
    }
    public static void UpdateTotalHeavyBanditsKilled()
    {
        totalEnemiesKilled++;
        totalHeavyBanditsKilled++;
    }

    public static void UpdateTotalLightBanditsKilled()
    {
        totalEnemiesKilled++;
        totalLightBanditsKilled++;
    }
    public static void UpdateTotalBanditsKilled()
    {
        totalEnemiesKilled++;
    }
    public static void UpdateBestScore(int score)
    {
        bestScore = score;
    }

    public static void UpdateTotalTimeLived(float time)
    {
        totalTimeLived += time;
        
        if (time > bestTime)
            bestTime = time;
    }

    public static void UpdateTotalPotionsConsumed()
    {
        totalPotionsConsumed++;
    }
    public static void AddCoin(int amount)
    {
        coin += amount;
        Instance.coinText.text = coin + "";
    }

    public static void ResetCoin()
    {
        coin = 0;
        Instance.coinText.text = coin + "";
    }

    public void UpdateUI()
    {
        if (totalTimeLivedText != null)
            Instance.totalTimeLivedText.text = "      Total Time Lived: " + (int) totalTimeLived / 60 + ":" + (int) totalTimeLived % 60;
        if (totalPotionsConsumedText != null)
            Instance.totalPotionsConsumedText.text = "      Total Potions Consumed: " + totalPotionsConsumed;
        if (bestScoreText != null)
            Instance.bestScoreText.text = "      Best Score: " + bestScore;
        if (bestTimeText != null)
            Instance.bestTimeText.text = "      Best Time: " + (int) bestTime / 60 + ":" + (int) bestTime % 60;
        if (totalLightBanditsKilledText != null)
            Instance.totalLightBanditsKilledText.text = "      Total Light Bandits Killed: " + totalLightBanditsKilled;
        if (totalBanditsKilledText != null)
            Instance.totalBanditsKilledText.text = "      Total Enemies Killed: " + totalEnemiesKilled;
        if (totalHeavyBanditsKilledText != null)
            Instance.totalHeavyBanditsKilledText.text = "      Total Heavy Bandits Killed: " + totalHeavyBanditsKilled;

        if (maxPlayerHealthText != null)
            Instance.maxPlayerHealthText.text = "      Player Health " + maxPlayerHealth;
        if (attackDamageText != null)
            Instance.attackDamageText.text = "      Attack Damage: " + attackDamage;
        if (healthRegenText != null)
            Instance.healthRegenText.text = "      Health Regen: " + healthRegen;
        if (luckText != null)
            Instance.luckText.text = "      Luck: " + luck;
        if (potionDurationText != null)
            Instance.potionDurationText.text = "      Potion Duration: " + potionDuration;
        if (extraBanditPowerText != null)
            Instance.extraBanditPowerText.text = "      Extra enemy power: " + extraBanditPower;
    }

}
