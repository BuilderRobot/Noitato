using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "Items/Projectile")]
public class ProjectileSO : ItemSO
{
    public float baseDamage;
    public float baseSpeed;
    public float baseLifetime;
    public int basePierce;
    public int baseBounces;

    public List<StatusEffectSO> baseEffects;
}

public class ProjectileInstance : ItemInstance
{
    public float damage;
    public float speed;
    public float lifetime;
    public int pierce;
    public int bounces;

    public List<StatusEffect> effects;

    //also calls the constructor of ItemInstance with base(so)
    public ProjectileInstance(ProjectileSO so) : base(so)
    {
        damage = so.baseDamage;
        speed = so.baseSpeed;
        lifetime = so.baseLifetime;
        pierce = so.basePierce;
        bounces = so.baseBounces;

        effects = new List<StatusEffect>();
        foreach(StatusEffectSO effect in so.baseEffects)
        {
            effects.Add(effect.CreateInstance());
        }
    }

    public ProjectileInstance Copy()
    {
        ProjectileInstance copy = new ProjectileInstance((ProjectileSO)definition);

        copy.damage = damage;
        copy.speed = speed;
        copy.lifetime = lifetime;
        copy.pierce = pierce;
        copy.bounces = bounces;

        copy.effects = new List<StatusEffect>();
        copy.effects.AddRange(effects);

        return copy;
    }

    public void AddStatusEffect(StatusEffect effect)
    {
        effects.Add(effect);
    }
}