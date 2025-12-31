using UnityEngine;

public abstract class IModifierSO : ScriptableObject
{
    // Returns a new runtime instance of an IModifier
    public abstract IModifier CreateInstance();
}

public interface IModifier
{
    void Apply(ProjectileInstance projectileInstance);
}