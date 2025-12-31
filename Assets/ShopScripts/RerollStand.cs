using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RerollStand : MonoBehaviour
{
    public GameObject buyPopup;
    public GameObject tooltipPopup;

    public TextMeshProUGUI costText;

    public GameObject playerObject;
    public ShopManager shopManager;

    public int rerollCost;

    private PlayerUI playerUI;
    private Stats playerStats;

    //for input
    void OnEnable()
    {
        if (InputManager.Instance == null) Debug.Log("instance");
        InputManager.Instance.OnBuyItem += BuyItem;
    }
    void OnDisable()
    {
        InputManager.Instance.OnBuyItem -= BuyItem;
    }

    void Awake()
    {
        buyPopup.SetActive(false);
        tooltipPopup.SetActive(false);

        playerStats = playerObject.GetComponent<Stats>();
        costText.text = "" + rerollCost;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //dont show if collision isnt the player
        if (other.GetComponent<PlayerUI>() == null) return;

        tooltipPopup.SetActive(true);
        buyPopup.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerUI>() != null)
        {
            buyPopup.SetActive(false);
            tooltipPopup.SetActive(false);
        }
    }

    void BuyItem()
    {
        //dont buy item if player isnt close enough for buy button to be active
        if (!buyPopup.activeInHierarchy) return;

        //cost analysis
        int money = playerStats.GetMoney();

        //check if we have enough money
        if (!(money >= rerollCost)) return;

        //item bought!
        playerStats.AddMoney(-1 * rerollCost);

        shopManager.RandomizeItems();
    }

}
