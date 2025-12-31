using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Speed")]
public class SpeedModSO : IModifierSO
{
    public float bonus = 10f;
    public float multiplier = 1f;

    public override IModifier CreateInstance()
    {
        //randomize code here? take wave parameter maybe
        return new SpeedMod(bonus, multiplier);
    }
}
