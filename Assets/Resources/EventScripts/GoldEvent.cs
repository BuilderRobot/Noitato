using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SpellEvents/Gold")]
public class GoldEvent : EventSO
{
    public int goldAmount = 10;

    public override void Apply(GameObject caster)
    {
        Stats casterStats = caster.GetComponent<Stats>();
        if (casterStats != null)
        {
            casterStats.AddMoney(goldAmount);
        }
    }
}
