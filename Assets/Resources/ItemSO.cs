using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ItemSO : ScriptableObject
{
    public string displayName;
    public Sprite sprite;
    public Color32 color = new Color32(255, 255, 255, 255);
    public string description;
    public int cost;
}

public abstract class ItemInstance
{
    public ItemSO definition;

    public string displayName;
    public Sprite sprite;
    public Color32 color = new Color32(255, 255, 255, 255);
    public string description;
    public int cost;

    public bool bought;
    public bool equipped;
    public GameObject owner; //player or enemy object for casting/equipping

    public ItemInstance(ItemSO def)
    {
        definition = def;

        displayName = def.displayName;
        sprite = def.sprite;
        color = def.color;
        description = def.description;
        cost = def.cost;

        bought = false;
        equipped = false;
        owner = null;
    }

    //if the children classes don't override these functions, the base ones will be called automatically when invoking their name
    //otherwise, the child classes are free to override these functions
    //they can also call base.FuncName() to get these
    public virtual void BuyItem()
    {
        bought = true;
        Debug.Log("bought " + definition.displayName);
    }

    public virtual void SellItem()
    {
        bought = false;
        Debug.Log("sold " + definition.displayName);
    }

    public virtual void Equip()
    {
        equipped = true;
    }

    public virtual void Unequip()
    {
        equipped = false;
    }

    public bool isEquipped()
    {
        return equipped;
    }
}