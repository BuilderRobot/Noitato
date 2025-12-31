using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ProjectileData
{
    private float damage;
    private DamageEffect damageEffect;

    public float speed;
    public float lifetime;
    public int pierce;
    public int bounces;
    public Color32 color;

    public List<StatusEffect> effects;
    

    public ProjectileData(float damage, float speed, float lifetime) 
    {

    }


    //may be necessary idk
    public ProjectileData Copy()
    {
        ProjectileData copy = new ProjectileData(this.damage, this.speed, this.lifetime);
        copy.pierce = this.pierce;
        copy.bounces = this.bounces;
        copy.color = this.color;

        copy.effects = new List<StatusEffect>();
        copy.effects.AddRange(this.effects);

        return copy;
    }


    /*    public static ProjectileData operator +(ProjectileData a, ProjectileData b)
    {
        ProjectileData combined = new ProjectileData();

        //add stats
        combined.damage = a.damage + b.damage; MUST UPDATE STATUS EFFECT IF U CHOOSE TO USE THIS LATER
        combined.speed = a.speed + b.speed;
        combined.lifetime = a.lifetime + b.lifetime; 
        combined.pierce = a.pierce + b.pierce;
        combined.bounces = a.bounces + b.bounces;

        //keep a's color
        combined.color = a.color;

        //add together status effect lists
        combined.effects = new List<StatusEffect>();
        if(a.effects != null) combined.effects.AddRange(a.effects);
        if(b.effects != null) combined.effects.AddRange(b.effects);

        return combined;
    }*/
}