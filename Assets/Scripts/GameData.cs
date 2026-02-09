using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int coin;
    public float totalTimeLived;
    public float bestTime;
    public int totalLightBanditsKilled;
    public int totalHeavyBanditsKilled;
    public int totalPotionsConsumed;
    public int totalEnemiesKilled;
    public int bestScore;

    public int healthLevel;
    public int strengthLevel;
    public int luckLevel;
    public int potionUpgradeLevel;
    public int curseLevel;
    public int healthRegenLevel;

    public GameData ()
    {
        coin = GameVariables.coin;
        totalTimeLived = GameVariables.totalTimeLived;
        bestTime = GameVariables.bestTime;
        totalLightBanditsKilled = GameVariables.totalLightBanditsKilled;
        totalHeavyBanditsKilled = GameVariables.totalHeavyBanditsKilled;
        totalPotionsConsumed = GameVariables.totalPotionsConsumed;
        totalEnemiesKilled = GameVariables.totalEnemiesKilled;
        bestScore = GameVariables.bestScore;

        healthLevel = GetStatLevel(StatType.Health);
        strengthLevel = GetStatLevel(StatType.Strength);
        luckLevel = GetStatLevel(StatType.Luck);
        potionUpgradeLevel = GetStatLevel(StatType.PotionUpgrade);
        curseLevel = GetStatLevel(StatType.Curse);
        healthRegenLevel = GetStatLevel(StatType.HealthRegen);
    }

    int GetStatLevel(StatType stat)
    {
        if (GameVariables.currentLevels.TryGetValue(stat, out int value))
            return value;
        return 0;
    }
}
