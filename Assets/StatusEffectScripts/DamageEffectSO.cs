using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//scriptable object for creation in the editor
//deals a ProjectileInstance's damage when hitting an enemy
[CreateAssetMenu(menuName = "StatusEffects/Damage")]
public class DamageEffectSO : StatusEffectSO
{

    public override StatusEffect CreateInstance()
    {
        return new DamageEffect();
    }
}