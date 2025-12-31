using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; //important for doing stuff with UI

public class Enemy : MonoBehaviour
{
    //player
    private GameObject player;
    private Stats playerStats;

    //health
    private Stats stats;
    public HealthBar healthBar;

    //self
    private Rigidbody2D rb;
    private Vector2 resetPos = new Vector2(0, 60);

    void Awake()
    {
        stats = GetComponent<Stats>();

        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakePlayer(GameObject p)
    {
        player = p;
        //Debug.Log(player);
        playerStats = player.GetComponent<Stats>();
    }

    public void Spawn(Vector3 spawnPos, EnemyType type)
    {
        gameObject.SetActive(true);

        transform.position = spawnPos;

        // change the enemy's sprite to match the type
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        //random color
        Color rand = new Color(
            Random.Range(0.5f, 1),
            Random.Range(0.5f, 1),
            Random.Range(0.5f, 1),
            1);
        sr.color = rand;
    }

    private void Reset()
    {   
        rb.velocity = Vector2.zero;
        transform.position = resetPos; 

        playerStats.AddMoney(20);
        WaveManager.instance.EnemyDied(this); //inform waveManager of the death

        gameObject.SetActive(false);
    }

    public void UpdateHealthUI(float currentHealth)
    {
        healthBar.SetHealth(currentHealth);
        if (currentHealth <= 0) Reset();
    }

    public void UpdateMaxHealthUI(int newMaxHealth)
    {
        healthBar.SetMaxHealth(newMaxHealth);
    }
}
