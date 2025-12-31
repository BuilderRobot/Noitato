using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Backpack : MonoBehaviour
{
    public GameObject backpackUIContainer;
    public GameObject wandUIContainer;

    public List<GameObject> backpackSlots = new List<GameObject>();
    
    //inventory prefabs
    public GameObject inventorySlotPrefab;
    public GameObject inventoryItemPrefab;

    private GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        player = gameObject;
        SetSlots(6);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetSlots(int slots)
    {
        int currentSlots = backpackSlots.Count;

        for(int i = currentSlots; i < slots; i++)
        {
            GameObject newSlot = Instantiate(inventorySlotPrefab, backpackUIContainer.transform);
            backpackSlots.Add(newSlot);
        }
    }

    //creates a new InventoryItem prefab and initializes it with the data from ItemInstance, then puts in under the first open backpack slot
    public void AddItem(ItemInstance itemSold)
    {
        //create item
        InventorySlot firstOpenSlot = GetFirstOpenSlot();
        GameObject itemObject = Instantiate(inventoryItemPrefab, firstOpenSlot.transform);

        //image and color
        Image image = itemObject.GetComponent<Image>();
        image.sprite = itemSold.sprite;
        image.color = itemSold.color;

        //item
        InventoryItem item = itemObject.GetComponent<InventoryItem>();
        item.Initialize(itemSold.definition);

        //put in backpack
        firstOpenSlot.item = item;
    }

    //returns the first open InventorySlot in the backpack or null if all slots are full
    public InventorySlot GetFirstOpenSlot()
    {
        foreach(GameObject slotObject in backpackSlots)
        {
            InventorySlot slot = slotObject.GetComponent<InventorySlot>();
            if(slot.IsEmpty())
            {
                return slot;
            }
        }
        return null;
    }

}
