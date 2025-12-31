using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//scriptable object for creation in the editor
[CreateAssetMenu(menuName = "StatusEffects/Fire")]
public class FireEffectSO : StatusEffectSO
{
    public float damage = 1f;
    public float duration = 1f;
    public float interval = 1f;

    public override StatusEffect CreateInstance()
    {
        return new FireEffect(damage, duration, interval);
    }
}