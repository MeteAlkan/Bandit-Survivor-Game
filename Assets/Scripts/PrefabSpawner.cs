using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabSpawner : MonoBehaviour
{
    public static int banditNum;
    public static int bossNum = 0;
    public LayerMask enemyLayer;
    public Vector2 spawnSize = new Vector2(3, 3); // Size of the area to check
    [Range(0, 1)] public static float cooldownRateDeduction = 0f;

    [SerializeField] Transform dummySpawnPoint;
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] GameObject[] bossPrefabs;
    [SerializeField] GameObject[] potionPrefabs;
    [SerializeField] float minumumSpawnRate = 2.5f;
    [SerializeField] float spawnRateDecrease = 0.3f;
    [SerializeField] float spawnRate = 8f;
    [SerializeField] spawnType type;
    [SerializeField] int maxBanditNum = 10;
    private enum spawnType { enemy, potion };
    private float timeForIncreasingSpawnRate = 0f;
    private float timeElapsedFromSpawn= 0f;
    private bool isSpawning = true;
    private Transform player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        double chance = GameVariables.luck + 0.1;
        timeForIncreasingSpawnRate += Time.deltaTime; 
        timeElapsedFromSpawn += Time.deltaTime;

        if (isSpawning && type == spawnType.enemy)
        {
            if (timeElapsedFromSpawn - timeElapsedFromSpawn * cooldownRateDeduction > spawnRate && banditNum < maxBanditNum)
            {
                int randEnemy = Random.Range(0, enemyPrefabs.Length);
                int randomBoss = Random.Range(0, bossPrefabs.Length);
                int randSpawnX = GetRandomSpawnX(player.position.x, 8, 6);
                Collider2D hit = Physics2D.OverlapBox(new Vector2(randSpawnX, dummySpawnPoint.position.y), spawnSize, 0f, enemyLayer);
                if (hit != null)
                    return;
                GameObject enemy;

                if (Random.value < 0.10 && bossNum == 0)
                {
                    enemy = Instantiate(bossPrefabs[randomBoss], new Vector3(randSpawnX, dummySpawnPoint.position.y, dummySpawnPoint.position.z), bossPrefabs[randomBoss].transform.rotation);
                    bossNum++;
                }
                else
                    enemy = Instantiate(enemyPrefabs[randEnemy], new Vector3(randSpawnX, dummySpawnPoint.position.y - 0.8f, dummySpawnPoint.position.z), enemyPrefabs[randEnemy].transform.rotation);

       
                if (enemy.GetComponent<Bandit>())
                {
                    Bandit bandit = enemy.GetComponent<Bandit>();
                    bandit.ApplyEffects(GameVariables.extraBanditPower);
                    bandit.PrintCurrent();
                }
                else if (enemy.GetComponent<RangedEnemy>())
                {
                    RangedEnemy bandit = enemy.GetComponent<RangedEnemy>();
                    bandit.ApplyEffects(GameVariables.extraBanditPower);
                    bandit.PrintCurrent();
                }

                timeElapsedFromSpawn = 0f;
                banditNum++;
            }
        }

        if ((timeForIncreasingSpawnRate >= 10) && type == spawnType.enemy && spawnRate != minumumSpawnRate) 
        {
            if (spawnRate - spawnRateDecrease > minumumSpawnRate)
                spawnRate -= spawnRateDecrease;      
            else if (spawnRate != minumumSpawnRate) 
                spawnRate = minumumSpawnRate;

            timeForIncreasingSpawnRate = 0;
        }

        if (type == spawnType.potion)
        { 
            if (timeElapsedFromSpawn > spawnRate)
            {
                if (chance > Random.value)
                    CreateAPotion();
                
                timeElapsedFromSpawn = 0f;
            }
        }
    }

    void CreateAPotion()
    {
        
        int randPotion = Random.Range(0, potionPrefabs.Length);
        int randSpawnPointX = GetRandomSpawnX(player.position.x, 12, 2);

        Instantiate(potionPrefabs[randPotion], new Vector3(randSpawnPointX, dummySpawnPoint.position.y, dummySpawnPoint.position.z), transform.rotation);
    }
    int GetRandomSpawnX(float playerX, int upperLimit, int lowerLimit)
    {
        if (Random.value < 0.5f)
            return Random.Range((int)playerX - upperLimit, (int)playerX - lowerLimit); //Left
        else
            return Random.Range((int)playerX + lowerLimit, (int)playerX + upperLimit); //Right
    }
}