using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageEffect : StatusEffect
{

    public DamageEffect()
    {

    }

    public override void Apply(GameObject target, ProjectileInstance instance )
    {
        Stats stats = target.GetComponent<Stats>();
        if (stats != null)
        {
            float damage = instance.damage;
            stats.TakeDamage(damage);
        }
    }
}
