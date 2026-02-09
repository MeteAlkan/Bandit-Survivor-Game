using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public HeroKnight playerStats;
    public GameObject options;
    public GameObject statistics;
    public GameObject playerStatsMenu;
    public GameObject deathMessage;
    public GameObject startMenu;
    public GameObject helpMenu;
    public GameObject shopMenu;
    public Button onButton;
    public Button offButton;
    public static bool isPaused { get; private set; }
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    void Start()
    {
        isPaused = false;

        BloodOn(true);
    }
    public void OpenDeathMessage()
    {
        deathMessage.SetActive(true);
    }

    public void AdjustShop()
    {
        shopMenu.SetActive(!shopMenu.activeSelf);
        startMenu.SetActive(!startMenu.activeSelf);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && options != null)
        {
            PauseGame();
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            GameVariables.AddCoin(100);
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            GameVariables.ResetCoin();
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
        Time.timeScale = 1f;
    }
    public void PlayAgain()
    {
        deathMessage.SetActive(false);
        SceneManager.LoadScene("Game");
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (options.activeSelf)
            Time.timeScale = 1f;
        else
            Time.timeScale = 0f;

        isPaused = !isPaused;
        options.SetActive(!options.activeSelf);
    }

    public void LoadStartMenu()
    {
        statistics.SetActive(false);
        options.SetActive(false);
        helpMenu.SetActive(false);
        playerStatsMenu.SetActive(false);
        startMenu.SetActive(true);
    }

    public void LoadHelpMenu()
    {
        helpMenu.SetActive(true);
        startMenu.SetActive(false);
    }
    public void Settings()
    {
        //Currently empty
    }

    public void Statistics()
    {
        GameVariables.Instance.UpdateUI();
        startMenu.SetActive(false);
        statistics.SetActive(true);
    }

    public void PlayerStats()
    {
        GameVariables.Instance.UpdateUI();
        startMenu.SetActive(false);
        playerStatsMenu.SetActive(true);
    }
    public void BloodOn(bool start)
    {
        if (offButton == null || onButton == null)
            return;

        if (!start)
            HeroKnight.m_noBlood = !HeroKnight.m_noBlood;
        if (HeroKnight.m_noBlood)
        {
            offButton.GetComponent<Image>().color = Color.red;
            onButton.GetComponent<Image>().color = Color.gray;

            onButton.GetComponent<Button>().enabled = true;
            offButton.GetComponent<Button>().enabled = false;
            
        }
        else
        {
            offButton.GetComponent<Image>().color = Color.gray;
            onButton.GetComponent<Image>().color = Color.red;

            onButton.GetComponent<Button>().enabled = false;
            offButton.GetComponent<Button>().enabled = true;
        }

    }
    public void Return()
    {
        if (GameVariables.bestScore < playerStats.score)
            GameVariables.UpdateBestScore(playerStats.score);

        GameVariables.UpdateTotalTimeLived(playerStats.time);
        SceneManager.LoadScene("StartScreen");
    }

    public void QuitApplication()
    {
        Debug.Log("Exit");
        SaveSystem.SavePlayer();
        Application.Quit();
    }
}