using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public GameObject player;
    public EquipmentManager playerEquipmentManager;

    public GameObject inventorySlotPrefab;
    public GameObject inventoryItemPrefab;

    public GameObject wandUIContainer;
    public GameObject hatUIContainer;
    public GameObject armorUIContainer;
    public GameObject bootsUIContainer;

    public Equipment wand;
    public Equipment hat;
    public Equipment armor;
    public Equipment boots;

    public List<GameObject> wandSlots;
    public List<GameObject> hatSlots;
    public List<GameObject> armorSlots;
    public List<GameObject> bootsSlots;

    public GameObject wandIndicator;
    public GameObject hatIndicator;
    public GameObject armorIndicator;
    public GameObject bootsIndicator;

    [Header("Autocast should only be available for the wand")]
    public bool autocast;

    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Initialize()
    {
        wandSlots = new List<GameObject>();
        for(int i = 0; i < playerEquipmentManager.wand.numSpellSlots; i++)
        {
            Instantiate(inventorySlotPrefab, wandUIContainer.transform);
        }

        hatSlots = new List<GameObject>();
        for (int i = 0; i < playerEquipmentManager.hat.numSpellSlots; i++)
        {
            Instantiate(inventorySlotPrefab, hatUIContainer.transform);
        }

        armorSlots = new List<GameObject>();
        for (int i = 0; i < playerEquipmentManager.armor.numSpellSlots; i++)
        {
            Instantiate(inventorySlotPrefab, armorUIContainer.transform);
        }

        bootsSlots = new List<GameObject>();
        for (int i = 0; i < playerEquipmentManager.boots.numSpellSlots; i++)
        {
            Instantiate(inventorySlotPrefab, bootsUIContainer.transform);
        }
    }

    public List<ItemWrapper> GetItemsFromSlots(List<GameObject> slotObjects)
    {
        List<ItemWrapper> itemWrappers = new List<ItemWrapper>();

        for(int i = 0; i < slotObjects.Count; i++)
        {
            GameObject slotObject = slotObjects[i];
            if (slotObject == null) continue;
            InventorySlot slot = slotObject.GetComponent<InventorySlot>();

            if(slot == null) continue;
            InventoryItem item = slot.GetItem();

            if (item == null) continue;
            ItemWrapper itemWrapper = item.GetWrapper();

            itemWrappers.Add(itemWrapper);
        }

        return itemWrappers;
    }

    public void ChangedSlots(Equipment equipment)
    {
        List<GameObject> slots = GetSlotsFromEquipment(equipment);
        List<ItemWrapper> newItems = GetItemsFromSlots(slots);
        playerEquipmentManager.UpdateSpells(equipment, newItems);

    }

    private List<GameObject> GetSlotsFromEquipment(Equipment equipment)
    {
        if (equipment == wand) return wandSlots;  
        else if (equipment == hat) return hatSlots;
        else if (equipment == armor) return armorSlots;
        else if (equipment == boots) return bootsSlots;
        else
        {
            Debug.LogWarning("Trying to update equipment in InventoryManager that doesn't exist");
            return null;
        }
    }

    public void CreateSlot(GameObject UIContainer)
    {
        GameObject newSlot = Instantiate(inventorySlotPrefab, UIContainer.transform);
    }

    //takes and ItemSO blueprint and creates a GameObject item for the player's inventory
    public void CreateItem(ItemSO itemSO, GameObject slot)
    {
        GameObject itemObject = Instantiate(inventoryItemPrefab);

        //for sprite
        Image image = itemObject.GetComponent<Image>();
        image.sprite = itemSO.sprite;
        image.color = itemSO.color;

        //for item
        InventoryItem item = itemObject.GetComponent<InventoryItem>();
        item.Initialize(itemSO);
        item.Equip();

        //for player-specific inventory UI 
        slot.GetComponent<InventorySlot>().item = item;

        
        //slot.GetComponent<InventorySlot>().equipment = this; // todo
    }

    private GameObject GetIndicatorFromEquipment(Equipment equipment)
    {
        if (equipment == wand) return wandIndicator;
        else if (equipment == hat) return hatIndicator;
        else if (equipment == armor) return armorIndicator;
        else if (equipment == boots) return bootsIndicator;
        else
        {
            Debug.LogWarning("you somehow got the wrong indicator");
            return null;
        }
    }

    //move indicator to spell at index
    //automatically enables indicator
    public void MoveIndicatorToIndex(Equipment equipment, int index)
    {
        //check bounds
        if (index < 0 || index >= equipment.numSpellSlots)
        {
            Debug.LogWarning("indicator index out of bounds");
            return;
        }

        List<GameObject> slots = GetSlotsFromEquipment(equipment);
        GameObject indicator = GetIndicatorFromEquipment(equipment);

        indicator.SetActive(true); //set active if not already
        indicator.transform.SetParent(slots[index].transform, false);
        indicator.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    public void DisableIndicator(Equipment equipment)
    {
        GameObject indicator = GetIndicatorFromEquipment(equipment);
        indicator.SetActive(false);
    }

    public GameObject GetPlayer()
    {
        return player;
    }
}
