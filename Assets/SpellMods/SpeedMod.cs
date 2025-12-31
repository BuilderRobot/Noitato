using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedMod : IModifier
{
    public float bonus;
    public float multiplier = 1f;

    public SpeedMod(float bonus, float multiplier)
    {
        this.bonus = bonus;
        this.multiplier = multiplier;
    }

    public void Apply(ProjectileInstance instance)
    {
        instance.speed += bonus;
        instance.speed *= multiplier;
    }
}
