using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemStand : MonoBehaviour
{
    public GameObject buyPopup;
    public GameObject tooltipPopup;
    public TMP_Text nameText;
    public TMP_Text descriptionText;

    public bool itemBought;
    public ItemInstance itemToSell;
    public Image itemSprite;
    public TextMeshProUGUI costText;

    public GameObject playerObject;
    private PlayerUI playerUI;
    private Stats playerStats;
    private Backpack playerBackpack;

    public GameObject inventoryItemPrefab;

    //for input
    void OnEnable()
    {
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
        itemBought = false;

        playerUI = playerObject.GetComponent<PlayerUI>();
        playerStats = playerObject.GetComponent<Stats>();
        playerBackpack = playerObject.GetComponent<Backpack>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //dont show buy button if item was already bought
        if (itemBought) return;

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
        //dont buy item if it was already bought
        if (itemBought)
        {
            Debug.Log("item already bought");
            return;
        }

        //dont buy item if player isnt close enough for buy button to be active
        if (!buyPopup.activeInHierarchy) return;

        //cost analysis
        int money = playerStats.GetMoney();
        int cost = itemToSell.cost;

        //check if we have enough money
        if (!(money >= cost))
        {
            Debug.Log("not enough money");
            return;
        }

        //check if we have an open backpack slot
        if (playerBackpack.GetFirstOpenSlot() == null)
        {
            Debug.Log("no open backpack slots!");
            return;
        }

        //item bought!
        itemBought = true;
        playerStats.AddMoney(-1 * cost);

        //make item stand sprite disappear
        itemSprite.color = new Color32(0, 0, 0, 0); //invisible

        //disable buy button
        buyPopup.SetActive(false);

        //create new inventory item from item instance
        playerBackpack.AddItem(itemToSell);

    }

    public void SetItem(ItemInstance newItem)
    {
        itemToSell = newItem;

        //update sprite
        itemSprite.sprite = itemToSell.sprite;
        itemSprite.color = itemToSell.color;

        //update cost
        costText.text = "" + itemToSell.cost;

        //update state
        itemBought = false;

        //update tooltip
        nameText.text = itemToSell.displayName;
        descriptionText.text = itemToSell.description;
    }
}
