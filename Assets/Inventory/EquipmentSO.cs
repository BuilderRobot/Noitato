using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentSO : ScriptableObject
{
    public Sprite sprite;

    public float cooldownTime;
    public float maxMana;
    public float manaRegen;

    public bool isPlayerOwner;
    public bool autoaim;

    public int numSpellSlots;
    public List<ItemSO> starterItems;
   
}
