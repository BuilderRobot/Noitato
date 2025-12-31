using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//scriptable object for creation in the editor
[CreateAssetMenu(menuName = "StatusEffects/Slow")]
public class SlowEffectSO : StatusEffectSO
{
    public float duration;
    public float multiplier;

    public override StatusEffect CreateInstance()
    {
        return new SlowEffect(duration, multiplier);
    }
}