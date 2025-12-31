using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//runtime class, create a new instance for each projectile
public class SlowEffect : StatusEffect
{
    public float duration;
    public float multiplier;

    public SlowEffect(float duration, float multiplier)
    {
        this.duration = duration;
        this.multiplier = multiplier;
    }

    public override void Apply(GameObject target, ProjectileInstance instance)
    {
        Stats stats = target.GetComponent<Stats>();
        if (stats != null) stats.ApplySlow(duration, multiplier);
    }
}

