using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; //for waveTimerUI

public class WaveManager : MonoBehaviour
{
    public static WaveManager instance;

    private EquipmentManager playerEquipmentManager;

    //for creating enemy list
    private List<EnemyType> enemiesToSpawn = new List<EnemyType>();
    public List<EnemyType> enemyTypeList = new List<EnemyType>();
    public int currentWave;
    public int waveCoins;

    //wave timer variables
    public float enemySpawnInterval;
    public float waveDuration;
    public float currentWaveTime;
    public float remainingTime;
    public float spawnTimer;
    public TMP_Text waveTimerUI;

    //for spawning enemies
    public GameObject EnemyPrefab;
    public GameObject player;
    private int enemyIndex = 0;
    private Enemy[] enemies = new Enemy[100];
    private HashSet<Enemy> aliveEnemies = new HashSet<Enemy>(); //iterable hashmap
    private int remainingEnemies = 0;

    //for UI
    public ShopManager shop;
    private bool didOpenShopOnWaveEnd = false;
    public GameObject waveUI;

    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        playerEquipmentManager = player.GetComponent<EquipmentManager>();

        currentWave = 0; //incremented in GenerateWave

        //set up enemy pooling array
        for (int i = 0; i < enemies.Length; i++)
        {
            GameObject newEnemy = Instantiate(EnemyPrefab);
            newEnemy.SetActive(false); //initially inactive

            //give enemy the player gameObject because it won't take the public field because it's a prefab
            newEnemy.GetComponent<FollowPlayer>().TakePlayer(player);
            newEnemy.GetComponent<Enemy>().TakePlayer(player);

            enemies[i] = newEnemy.GetComponent<Enemy>();
        }

        
        GenerateWave();
        //int maxSpawnGroup = 4; //calculate spawn group (idea)
    }

    // Update is called once per frame
    void Update()
    {
        if(spawnTimer <= 0 && enemiesToSpawn.Count > 0)
        {
            SpawnEnemy();
        }
        else
        {
            spawnTimer -= Time.deltaTime;
        }
        currentWaveTime += Time.deltaTime;

        //open shop
        if(!didOpenShopOnWaveEnd && GetRemainingEnemies() == 0 && GetRemainingTime() == 0)
        {
            shop.OpenShop();
            //shop.RandomizeItems();
            didOpenShopOnWaveEnd = true; //so we only open the shop once on the end of a wave
        }

        //update wave timer UI
        remainingTime = waveDuration - currentWaveTime;
        waveTimerUI.text = (remainingTime > 0) ? "" + (int)(remainingTime + 1) : ("" + 0); //display timeRemaining if > 0, else 0
    }

    private void SpawnEnemy()
    {
        //TODO: check for valid spawn location (not inside existing enemy)

        //get enemy type
        EnemyType type = enemiesToSpawn[0];
        enemiesToSpawn.RemoveAt(0);

        //get enemy 
        Enemy enemyToSpawn = enemies[enemyIndex];
        enemyIndex = (enemyIndex + 1) % enemies.Length; //increment pooling array index

        //calculate spawn position
        Vector3 spawnPos = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), 0);

        //reset timer
        spawnTimer = enemySpawnInterval;

        //spawn enemy
        enemyToSpawn.Spawn(spawnPos, type);

        aliveEnemies.Add(enemyToSpawn);
        remainingEnemies++;
    }

    public void GenerateWave()
    {
        shop.CloseShop();
        waveUI.SetActive(true);

        currentWaveTime = 0f;
        spawnTimer = 0f;
        currentWave++;

        waveDuration = currentWave * 5f;
        remainingTime = waveDuration;

        waveCoins = currentWave * 10; //calculate wave coins 
        GenerateEnemiesToSpawn();
        enemySpawnInterval = (float)waveDuration / (float)enemiesToSpawn.Count;

        didOpenShopOnWaveEnd = false; //reset so shop opens at the end of the next wave

        //resetting player
        Stats playerStats = player.GetComponent<Stats>();
        playerStats.SetCurrentHealth((float)playerStats.GetMaxHealth()); //put player at max health
        player.transform.position = Vector3.zero;

       

        //TODO: void all projectiles (currentWave > 1 because we dont need it and projectile array hasn't finished initializing yet)
        //if (currentWave > 1) player.GetComponent<PlayerShoot>().ResetProjectiles();
    }

    //resets enemiesToSpawn
    //spends coins to fill up enemiesToSpawn with enemies of a random type
    //will have 0 remaining coins after
    public void GenerateEnemiesToSpawn()
    {
        enemiesToSpawn.Clear();

        while(waveCoins > 0)
        {
            //get cost of a random enemy type
            int randomEnemyID = Random.Range(0, enemyTypeList.Count);
            int enemyCost = enemyTypeList[randomEnemyID].cost;

            //deduct cost
            waveCoins -= enemyCost;

            if (waveCoins < 0)
            {
                waveCoins = 0;
                break;
            }
            enemiesToSpawn.Add(enemyTypeList[randomEnemyID]); //add to list
        }
    }

    public float GetRemainingTime()
    {
        return (remainingTime > 0) ? remainingTime : 0f;
    }

    public int GetRemainingEnemies()
    {
        return remainingEnemies;
    }

    public void EnemyDied(Enemy enemy)
    {
        aliveEnemies.Remove(enemy);
        remainingEnemies--;

        playerEquipmentManager.EnemyKilled();
    }

    //returns the nearest living enemy or null otherwise
    public Enemy GetNearestEnemy(Vector3 position)
    {
        float closestDist = float.MaxValue;
        Enemy closestEnemy = null;

        foreach(Enemy enemy in aliveEnemies)
        {
            if (enemy == null) continue;

            Vector3 pos = enemy.transform.position;
            Vector2 diff = (Vector2)pos - (Vector2)position;

            float squaredDistance = diff.sqrMagnitude;

            if (squaredDistance < closestDist)
            {
                closestDist = squaredDistance;
                closestEnemy = enemy;
            }
        }
        return closestEnemy;
    }
}


[System.Serializable] //so we can edit the class in the editor
public class EnemyType
{
    public GameObject enemyPrefab;
    public int cost;
}
