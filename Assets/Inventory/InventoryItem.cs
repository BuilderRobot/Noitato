using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryItem : MonoBehaviour
{
    [SerializeField] private ItemSO itemDefinition;
    private ItemWrapper itemWrapper;
    private GameObject player;

    void Awake()
    {
        // Initialize wrapper if an itemDefinition was set in the inspector
        if (itemDefinition == null) return;

        player = InventoryManager.Instance.GetPlayer();

        itemWrapper = new ItemWrapper(itemDefinition, player);
    }

    public void Initialize(ItemSO def)
    {
        itemDefinition = def;
        itemWrapper = new ItemWrapper(def, player);
    }

    public ItemWrapper GetWrapper()
    {
        return itemWrapper;
    }

    public ItemInstance GetInstance()
    {
        return itemWrapper?.GetInstance();
    }

    public ItemSO GetDefinition()
    {
        return itemDefinition;
    }

    public void Equip()
    {
        itemWrapper?.Equip();
    }

    public void Unequip()
    {
        itemWrapper?.Unequip();
    }
}
