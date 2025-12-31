using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SpellEvents/Damage")]
public class DamageEvent : EventSO
{
    public int damage = 1;

    public override void Apply(GameObject caster)
    {
        Stats casterStats = caster.GetComponent<Stats>();
        if (casterStats != null)
        {
            casterStats.TakeDamage(damage);
        }
    }
}
