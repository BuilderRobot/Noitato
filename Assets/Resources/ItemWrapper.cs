using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemWrapper
{
    private ItemSO itemDefinition;
    private ItemInstance itemInstance;
    private GameObject owner;

    public ItemWrapper(ItemSO def, GameObject owner)
    {
        itemDefinition = def;
        this.owner = owner;
        CreateInstance();
    }

    private void CreateInstance()
    {
        if (itemDefinition == null) return;

        if (itemInstance != null) return;

        //create the proper runtime type depending on the SO
        switch (itemDefinition)
        {
            case ProjectileSO projectileSO:
                itemInstance = new ProjectileInstance(projectileSO);
                break;
            case ModifierSO modifierSO:
                itemInstance = new ModifierInstance(modifierSO);
                break;
            case PassiveSO passiveSO:
                itemInstance = new PassiveInstance(passiveSO);
                break;
            case EventSpellSO eventSpellSO:
                itemInstance = new EventSpellInstance(eventSpellSO);
                break;
            default:
                Debug.LogWarning("ItemWrapper has an unrecognized ItemSO type: " + itemDefinition.GetType().Name);
                break;
        }

    }

    public ItemInstance GetInstance()
    {
        return itemInstance;
    }

    public ItemSO GetDefinition()
    {
        return itemDefinition;
    }

    public void Equip()
    {
        itemInstance?.Equip();
    }

    public void Unequip()
    {
        itemInstance?.Unequip();
    }
}
