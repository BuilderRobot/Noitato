using UnityEngine;

public abstract class EventSO : ScriptableObject
{
    public abstract void Apply(GameObject caster);
}
