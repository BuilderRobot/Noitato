using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Passive")]
public class PassiveSO : ItemSO
{
    public List<StatModifier> baseStatModifiers;
}

public class PassiveInstance : ItemInstance
{
    public List<StatModifier> statModifiers;

    public PassiveInstance(PassiveSO so) : base(so)
    {
        statModifiers = new List<StatModifier>();
        statModifiers.AddRange(so.baseStatModifiers);
    }

    public override void Equip()
    {
        base.Equip();

        foreach (StatModifier modifier in statModifiers)
        {
            if (modifier == null) continue;

            ChangeStats(owner, modifier.statName, modifier.amount);
        }
        
    }

    public override void Unequip()
    {
        base.Unequip();

        foreach (StatModifier modifier in statModifiers)
        {
            if (modifier == null) continue;

            ChangeStats(owner, modifier.statName, -1 * modifier.amount);
        }
    }

    private void ChangeStats(GameObject target, string statName, float amount)
    {
        if (target == null)
        {
            Debug.LogWarning("target was null");
            return;
        }

        Stats stats = target.GetComponent<Stats>();
        if (stats == null)
        {
            Debug.LogWarning("stats was null");
            return;
        }

        switch (statName.ToLower())
        {
            case "maxhealth":
                stats.IncreaseMaxHealth((int)amount);
                break;
            case "healthregen":
                stats.IncreaseHealthRegen(amount);
                break;
            case "speed":
                stats.IncreaseSpeed(amount);
                break;
            default:
                Debug.LogWarning("Stat name " + statName + " not found");
                break;
        }
    }
}