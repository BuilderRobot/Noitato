using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageMod : IModifier
{
    public float bonus;
    public float multiplier = 1f;

    public DamageMod(float bonus, float multiplier)
    {
        this.bonus = bonus;
        this.multiplier = multiplier;
    }

    public void Apply(ProjectileInstance instance)
    {
        instance.damage += bonus;
        instance.damage *= multiplier;
    }
}
