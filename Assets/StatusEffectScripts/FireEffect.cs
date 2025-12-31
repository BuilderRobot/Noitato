using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireEffect : StatusEffect
{
    public float damage;
    public float duration;
    public float interval;

    public FireEffect(float damage, float duration, float interval)
    {
        this.damage = damage;
        this.duration = duration;
        this.interval = interval;
    }

    public override void Apply(GameObject target, ProjectileInstance projectileInstance)
    {
        Stats stats = target.GetComponent<Stats>();
        if (stats != null) stats.ApplyFire(damage, duration, interval);
    }
}
