using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    //inventory
    public GameObject inventoryUI;
    public GameObject waveUI;

    //money 
    public TMP_Text moneyUIText;

    //crosshair
    public Transform crosshair;

    //health
    public TMP_Text healthRegenText;
    public TMP_Text healthText;
    public HealthBar healthBar;
    public float currentHealth = 0f;
    public int maxHealth = 0;

    //animation
    public Animator animator;

    //subscribe to input events
    void OnEnable()
    {
        InputManager.Instance.OnToggleInventory += ToggleInventory;
    }
    void OnDisable()
    {
        InputManager.Instance.OnToggleInventory -= ToggleInventory;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(new Vector2(Input.mousePosition.x, Input.mousePosition.y)); //mousePos in world coords
        Vector2 shootDir = (mousePos - new Vector2(transform.position.x, transform.position.y)).normalized; //shoot vector

        // update animation variables
        animator.SetFloat("CursorX", shootDir.normalized.x);
        animator.SetFloat("CursorY", shootDir.normalized.y);

        //crosshair
        RectTransform crosshairRect = crosshair.GetComponent<RectTransform>();
        crosshairRect.position = Input.mousePosition;

    }

    public void UpdateMoneyUI(int money)
    {
        moneyUIText.text = "" + money;
    }

    public void UpdateHealthRegenUI(float regen)
    {
        healthRegenText.text = "+" + regen.ToString("F1"); //round to 1 decimal point
    }

    public void UpdateMaxHealthUI(int maxHealth)
    {
        this.maxHealth = maxHealth;
        healthText.text = currentHealth + " / " + maxHealth;

        healthBar.SetMaxHealth(maxHealth);
    }

    public void UpdateHealthUI(float currentHealth)
    {
        this.currentHealth = currentHealth;
        healthText.text = currentHealth + " / " + maxHealth;

        healthBar.SetHealth(currentHealth);
    }

    public void ToggleInventory()
    {
        if(inventoryUI.activeSelf == false)
        {
            OpenInventory();
        }
        else
        {
            TooltipManager.Instance.HideTooltip();
            CloseInventory();
        }
    }

    public void OpenInventory()
    {
        inventoryUI.SetActive(true);
        waveUI.SetActive(false);
    }

    public void CloseInventory()
    {
        inventoryUI.SetActive(false);
        waveUI.SetActive(true);
    }
}
