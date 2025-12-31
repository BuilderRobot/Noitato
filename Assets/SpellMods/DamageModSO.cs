using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Damage")]
public class DamageModSO : IModifierSO
{
    public float bonus;
    public float multiplier = 1f;

    public override IModifier CreateInstance()
    {
        return new DamageMod(bonus, multiplier);
    }
}