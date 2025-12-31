using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "Items/Modifier")]
public class ModifierSO : ItemSO
{
    public List<IModifierSO> baseModifiers;
}

public class ModifierInstance : ItemInstance
{
    public List<IModifier> modifiers;

    //also calls the constructor of ItemInstance with base(so)
    public ModifierInstance(ModifierSO so) : base(so)
    {
        modifiers = new List<IModifier>();
        foreach(IModifierSO mod in so.baseModifiers)
        {
            modifiers.Add(mod.CreateInstance());
        }
    }

    public void ApplyAll(ProjectileInstance projectileInstance)
    {
        foreach (IModifier mod in modifiers)
        {
            if (mod == null) continue;
            mod.Apply(projectileInstance);
        }
    }
}