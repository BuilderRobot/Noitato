using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "Items/EventSpell")]
public class EventSpellSO : ItemSO
{
    public List<EventSO> events;
}

public class EventSpellInstance : ItemInstance
{
    public List<EventSO> events;

    public EventSpellInstance(EventSpellSO so) : base(so)
    {
        events = new List<EventSO>();
        foreach (EventSO Event in so.events)
        {
            events.Add(Event);
        }
    }
}
