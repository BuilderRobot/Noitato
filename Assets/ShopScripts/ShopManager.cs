using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    //shop item list
    private List<ItemSO> itemList;

    //shop stand list
    public List<ItemStand> itemStandList;

    void Awake()
    {
        //load all shopItems from resources folder
        itemList = new List<ItemSO>();

        ItemSO[] loadedPassives = Resources.LoadAll<ItemSO>("Passives");

        ItemSO[] loadedModifiers = Resources.LoadAll<ItemSO>("Modifiers");

        ItemSO[] loadedProjectiles = Resources.LoadAll<ItemSO>("Projectiles");

        ItemSO[] loadedEventSpells = Resources.LoadAll<ItemSO>("EventSpells");

        foreach (ItemSO item in loadedPassives)
        {
            itemList.Add(item);
        }
        foreach (ItemSO item in loadedModifiers)
        {
            itemList.Add(item);
        }
        foreach (ItemSO item in loadedProjectiles)
        {
            itemList.Add(item);
        }
        foreach (ItemSO item in loadedEventSpells)
        {
            itemList.Add(item);
        }

        RandomizeItems();
    }

    // Update is called once per frame
    void Update()
    {

    }

    //opening and closing shop
    public void OpenShop()
    {
        gameObject.SetActive(true);
    }

    public void CloseShop()
    {
        gameObject.SetActive(false);
    }

    public void ToggleShop()
    {
        if(gameObject.activeSelf) CloseShop();
        else OpenShop();
    }

    public void RandomizeItems()
    {
        ShuffleItemList();
        for(int i = 0; i < itemStandList.Count; i++)
        {
            //get stand
            ItemStand stand = itemStandList[i];

            //get and initialize a new random item
            ItemSO randItemSO = itemList[i];
            ItemInstance randItem = null;

            if (randItemSO is PassiveSO passiveSO)
            {
                randItem = new PassiveInstance(passiveSO);
            }
            else if (randItemSO is ModifierSO modifierSO)
            {
                randItem = new ModifierInstance(modifierSO);
            }
            else if (randItemSO is ProjectileSO projectileSO)
            {
                randItem = new ProjectileInstance(projectileSO);
            }
            else if(randItemSO is EventSpellSO eventSpellSO)
            {
                randItem = new EventSpellInstance(eventSpellSO);
            }

            stand.SetItem(randItem);
        }
    }

    private void ShuffleItemList()
    {
        int n = itemList.Count;
        while (n > 1)
        {
            n--;
            int rand = Random.Range(0, n + 1);
            ItemSO saved = itemList[rand];
            itemList[rand] = itemList[n];
            itemList[n] = saved;
        }
    }

    private ItemSO GetRandomItem()
    {
        int randIndex = Random.Range(0, itemList.Count);
        return itemList[randIndex];
    }
}

