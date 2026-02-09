using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatUpgradeUI : MonoBehaviour
{
    public Image icon;
    public Text nameText;
    public Transform boxContainer; // layout for ticks
    public Image boxPrefab;
    public Image tickPrefab;

    private StatUpgrade upgradeData;
    private ShopManager shopManager;

    private Image[] ticks;

    public void Initialize(StatUpgrade data, ShopManager manager)
    {
        upgradeData = data;
        shopManager = manager;

        icon.sprite = data.icon;
        nameText.text = data.upgradeName;

        ticks = new Image[data.maxLevel];

        CreateBoxes();

        // Click handler
        GetComponent<Button>().onClick.AddListener(() =>
        {
            shopManager.ShowSelectedUpgrade(upgradeData);
        });
    }

    private void CreateBoxes()
    {
        // Clear old boxes if reusing
        foreach (Transform child in boxContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < upgradeData.maxLevel; i++)
        {
            Image boxInstance = Instantiate(boxPrefab, boxContainer);
            ticks[i] = boxInstance;
        }
            UpdateUI();
    }

    public void UpdateUI()
    {
        foreach (Transform child in boxContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < upgradeData.maxLevel; i++)
        {
            Image box = Instantiate(boxPrefab, boxContainer);
            if (upgradeData.GetLevel() > i)
            {
                ticks[i] = Instantiate(tickPrefab, box.transform, false); // place tick on top of box
                ticks[i].rectTransform.anchoredPosition = Vector2.zero; // center tick
            }
        }
    }
}
