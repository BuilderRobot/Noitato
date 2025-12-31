using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Equipment
{
    public float cooldownTime;
    public float maxMana;
    public float manaRegen;

    public bool isPlayerOwner;
    public int numSpellSlots;

    //for casting
    public List<ItemWrapper> spells;
    private bool projectileExists;

    public bool autoaim;

    public GameObject owner;
    public GameObject player;

    public Equipment(EquipmentSO so, GameObject owner)
    {
        this.cooldownTime = so.cooldownTime;
        this.maxMana = so.maxMana;
        this.manaRegen = so.manaRegen;
        this.isPlayerOwner = so.isPlayerOwner;
        this.numSpellSlots = so.numSpellSlots;

        spells = new List<ItemWrapper>();

        //initializes the array of spell item wrappers
        //will be the correct length
        //items will be pulled from the starter item list or null
        for (int i = 0; i < so.numSpellSlots; i++)
        {
            if (i < so.starterItems.Count)
            {
                ItemSO itemSO = so.starterItems[i];
                ItemWrapper itemWrapper = new ItemWrapper(itemSO, owner);
                itemWrapper.Equip();
                spells.Add(itemWrapper);
            }
            else
            {
                spells.Add(null);
            }
        }

        projectileExists = false;

        autoaim = so.autoaim;

        this.owner = owner;
        player = InventoryManager.Instance.GetPlayer();        

        this.cooldownTime = so.cooldownTime;

        ChangedSlots();
    }

    List<ModifierInstance> modifiers = new List<ModifierInstance>();
    int spellIndex = 0;
    int spellsToCast = 0;

    public void Cast()
    {
        //sanity check
        if (!projectileExists) return;

        CollectModifiers();

        spellsToCast = 1;

        while (spellIndex < spells.Count && spellsToCast > 0)
        {

            ItemWrapper itemWrapper = spells[spellIndex];
            ItemInstance itemInstance = itemWrapper.GetInstance();

            //skip empty spells in the list
            if (itemInstance == null)
            {
                spellIndex++;
                continue;
            }

            if (itemInstance is ProjectileInstance projectileInstance)
            {
                ProjectileManager.Instance.ShootProjectile(projectileInstance, modifiers, owner, isPlayerOwner, autoaim);
                spellsToCast--;
            }
            else if(itemInstance is EventSpellInstance eventInstance)
            {
                TriggerEvent(eventInstance);
            }

            spellIndex++;
        }

        modifiers.Clear();

        //reset spellIndex if there are no projectiles left to cast
        int nextProj = FindNextSpell(spellIndex);
        if (nextProj < 0)
        {
            spellIndex = 0;
            InventoryManager.Instance.MoveIndicatorToIndex(this, FindNextSpell(0));
        }
        else
        {
            InventoryManager.Instance.MoveIndicatorToIndex(this, nextProj);
        }
    }

    void TriggerEvent(EventSpellInstance eventInstance)
    {
        modifiers.Clear();

        GameObject caster = owner;
        foreach(EventSO ev in eventInstance.events)
        {
            if (ev == null) continue;

            ev.Apply(caster);
        }
        spellsToCast--;
    }

    //returns true if theres a spell left to cast
    bool CollectModifiers()
    {
        modifiers.Clear();

        int nextProjIndex = FindNextSpell(spellIndex);

        if (nextProjIndex < 0) //no projectile
        {
            return false;
        }

        while (spellIndex < nextProjIndex)
        {
            ItemWrapper itemWrapper = spells[spellIndex];
            ItemInstance itemInstance = itemWrapper.GetInstance();

            //skip empty slots
            if (itemInstance == null)
            {
                spellIndex++;
                continue;
            }

            if (itemInstance is ProjectileInstance)
            {
                return true;
            }
            if(itemInstance is EventSpellInstance)
            {
                return true;
            }

            if (itemInstance is ModifierInstance mi) //modifier
            {
                modifiers.Add(mi);
            }

            spellIndex++;
        }

        return true;
    }

    //a function that lets this wand know when its spells were moved so that it can reset some values
    public void ChangedSlots()
    {
        spellIndex = 0;
        modifiers.Clear();

        int nextProjIndex = FindNextSpell(0); //search whole wand for next projectile

        if (nextProjIndex < 0) //no projectile spell
        {
            projectileExists = false;
            InventoryManager.Instance.DisableIndicator(this);
        }
        else //yes projectile spell
        {
            projectileExists = true;
            InventoryManager.Instance.MoveIndicatorToIndex(this, nextProjIndex);
        }

    }

    //returns the index of the next spell or -1 if there isn't one left
    //search includes currentIndex
    int FindNextSpell(int currentIndex)
    {
        for (int i = currentIndex; i < spells.Count; i++)
        {
            ItemWrapper itemWrapper = spells[spellIndex];
            ItemInstance itemInstance = itemWrapper.GetInstance();

            //skip empty slots
            if (itemInstance == null)
            {
                spellIndex++;
                continue;
            }

            if (itemInstance is ProjectileInstance) // found projectile
            {
                return i;
            }
            if(itemInstance is EventSpellInstance)
            {
                return i;
            }
        }
        return -1;
    }

    public void Copy(Equipment other)
    {
        Debug.Log("todo!");
    }
}
