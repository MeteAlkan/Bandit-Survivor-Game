using UnityEngine;

[CreateAssetMenu(fileName = "StatUpgrade", menuName = "StatUpgrade", order = 1)]
public class StatUpgrade : ScriptableObject
{
    public string upgradeName;
    public Sprite icon;
    public int maxLevel;
    public double incrementAmount;
    public int baseCost;
    public StatType statType; // Enum for Health, Strength, Luck, etc.
    private int currentLevel;

    [SerializeField] string information;
    public int GetCost()
    {
        return (int) (baseCost * (currentLevel + 1.43)); // simple cost scaling
    }

    public bool IncreaseLevel()
    {
        if (currentLevel < maxLevel)
        {
            currentLevel++;
            return true;
        }
        
        return false;
    }
    public bool AtMaxLevel()
    {
        return currentLevel == maxLevel;
    }

    public int GetLevel()
    {
        return currentLevel;
    }

    public void SetLevel(int currentLevel)
    {
        this.currentLevel = currentLevel; 
    }
    public string GetInformation()
    {
        return information + incrementAmount;
    }    
}

public enum StatType
{
    Health,
    Strength,
    Luck,
    PotionUpgrade,
    Curse,
    HealthRegen,
}
