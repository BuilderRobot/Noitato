using UnityEngine;

public abstract class StatusEffectSO : ScriptableObject
{
    public abstract StatusEffect CreateInstance();
}

public abstract class StatusEffect
{
    public abstract void Apply(GameObject target, ProjectileInstance instance);
}