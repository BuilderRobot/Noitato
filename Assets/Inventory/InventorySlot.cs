using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    public InventoryItem item;

    //equipment that this slot belongs to
    //null if backpack
    public Equipment equipment;
    public GameObject UIContainer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool IsEmpty()
    {
        return (item == null);
    }

    public InventoryItem GetItem()
    {
        return item;
    }

    public Equipment GetEquipment()
    {
        return equipment;
    }

    public GameObject GetUIContainer()
    {
        return UIContainer;
    }
}
