using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stats : MonoBehaviour
{
    private EquipmentManager equipmentManager;

    //health vars
    private float currentHealth;

    //health regen vars
    private float regenTimeThreshold;
    private float regenTimer = 0f;

    //actual stats
    private float damage;
    private const float baseSpeed = 12f;
    private float speed;
    private int maxHealth;
    private float healthRegen;

    private int money;

    //UI
    private PlayerUI playerUI;
    private Enemy enemy;

    // Start is called before the first frame update
    void Start()
    {
        playerUI = gameObject.GetComponent<PlayerUI>();
        enemy = gameObject.GetComponent<Enemy>();
        equipmentManager = gameObject.GetComponent<EquipmentManager>();

        //initial values
        damage = 1f;
        speed = 12f;
        maxHealth = 10;
        healthRegen = 0f;

        money = 0;

        //health bar initialization
        currentHealth = maxHealth;
        SetMaxHealth(maxHealth);
        SetCurrentHealth(maxHealth);
        SetHealthRegen(healthRegen);
    }

    // Update is called once per frame
    void Update()
    {

        if(currentHealth >= maxHealth)
        {
            return;
        }
        regenTimer += Time.deltaTime;
        if(regenTimer > regenTimeThreshold)
        {
            TakeDamage(-1); //heal 1 
            regenTimer = 0f; //reset timer
        }
    }


    //set functions
    //all set functions handle UI
    public void SetHealthRegen(float newRegen)
    {
        healthRegen = newRegen;

        if(healthRegen <= 0)
        {
            regenTimeThreshold = 1000f; //unreachable time
        }
        else
        {
            regenTimeThreshold = 1f / healthRegen;
        }

        if (playerUI != null) playerUI.UpdateHealthRegenUI(healthRegen);
        //no hp regen UI for enemies
    }

    public void SetMaxHealth(int max)
    {
        maxHealth = max;

        if(currentHealth > maxHealth) SetCurrentHealth(maxHealth);

        if (playerUI != null) playerUI.UpdateMaxHealthUI(maxHealth);
        if (enemy != null) enemy.UpdateMaxHealthUI(maxHealth);
    }

    public void SetCurrentHealth(float health)
    {
        currentHealth = health;

        if (playerUI != null) playerUI.UpdateHealthUI(currentHealth);
        if (enemy != null) enemy.UpdateHealthUI(currentHealth);
    }

    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }

    public void SetMoney(int newMoney)
    {
        money = newMoney;
        if(playerUI != null) playerUI.UpdateMoneyUI(money);
        //no money UI for enemies
    }


    //increase/decrease functions
    public void IncreaseMaxHealth(int increase)
    {
        SetMaxHealth(maxHealth + increase);
    }

    public void IncreaseHealthRegen(float increase)
    {
        SetHealthRegen(healthRegen + increase);
    }

    public void IncreaseDamage(float increase)
    {
        damage += increase;
    }

    public void TakeDamage(float damage)
    {
        SetCurrentHealth(currentHealth - damage);

        if(equipmentManager && damage > 0f) 
            equipmentManager.TookDamage(damage);
    }

    public void IncreaseSpeed(float increase)
    {
        SetSpeed(speed + increase);
    }

    public void AddMoney(int moneyToAdd)
    {
        SetMoney(money + moneyToAdd);
    }

    //accessor functions
    public float GetDamage()
    {
        return damage;
    }

    public float GetSpeed()
    {
        return speed;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public float GetHealthRegen()
    {
        return healthRegen;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMoney()
    {
        return money;
    }

    //slow
    private List<float> stackingSlows = new List<float>(); //slows that apply multiplicatively 
    private List<float> nonStackingSlows = new List<float>(); //slows to apply the largest in the list

    public void ApplySlow(float duration, float multiplier)
    {
        StartCoroutine(ApplyGreatestSlow(duration, multiplier));
    }
    
    public IEnumerator ApplyStackingSlow(float duration, float multiplier) //can only start coroutines in MonoBehavior scripts
    {
        stackingSlows.Add(multiplier);

        speed = baseSpeed;
        foreach (float mult in stackingSlows)
        {
            speed *= mult;
        }

        //keep game running, but return here after duration
        yield return new WaitForSeconds(duration);

        stackingSlows.Remove(multiplier);

        speed = baseSpeed;
        foreach (float mult in stackingSlows)
        {
            speed *= mult;
        }
    }

    public IEnumerator ApplyGreatestSlow(float duration, float multiplier)
    {
        nonStackingSlows.Add(multiplier);

        float greatestSlow = 1f;
        foreach (float mult in nonStackingSlows)
        {
            if(mult < greatestSlow) greatestSlow = mult;
        }

        speed = baseSpeed * greatestSlow;

        //keep game running, but return here after duration
        yield return new WaitForSeconds(duration);

        nonStackingSlows.Remove(multiplier);

        greatestSlow = 1f;
        foreach (float mult in nonStackingSlows)
        {
            if (mult < greatestSlow) greatestSlow = mult;
        }

        speed = baseSpeed * greatestSlow;
    }

    //fire
    public float currentBurnDuration = 0f;
    public bool onFire = false;

    public void ApplyFire(float damage, float duration, float interval)
    {
        currentBurnDuration = Mathf.Max(currentBurnDuration, duration);

        if (!onFire) StartCoroutine(FireCoroutine(damage, interval));
    }

    private IEnumerator FireCoroutine(float damage, float interval)
    {
        onFire = true;

        while (currentBurnDuration > 0f)
        {
            yield return new WaitForSeconds(interval);
            TakeDamage(damage);
            currentBurnDuration -= interval;
        }

        onFire = false;
    }

}
