using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SlotDropHandler : MonoBehaviour, IDropHandler
{
    void Start()
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log("Dropped: " + eventData.pointerDrag.name + " onto " + gameObject.name);

        //get dragged icon
        GameObject draggedIcon = eventData.pointerDrag;

        //get old slot item
        GameObject oldObject = draggedIcon.transform.parent.gameObject;
        InventorySlot oldSlot = oldObject.GetComponent<InventorySlot>();

        //get new slot item
        InventorySlot newSlot = gameObject.GetComponent<InventorySlot>();
        
        //swap the two items (newSlot item could be empty)
        InventoryItem saved = newSlot.item;
        newSlot.item = oldSlot.item;
        oldSlot.item = saved;

        //reparent dragged icon to new slot
        draggedIcon.transform.SetParent(gameObject.transform);

        //snap dragged icon to the middle of the new slot
        draggedIcon.GetComponent<RectTransform>().localPosition = Vector3.zero;

        //if other icon exists, reparent it to old slot and reset its position
        if (saved != null)
        {
            GameObject displacedIcon = saved.gameObject;
            displacedIcon.transform.SetParent(oldSlot.transform);
            displacedIcon.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        }

        //send notification to equipments
        Equipment oldEquipment = oldSlot.GetEquipment();
        if (oldEquipment != null) oldEquipment.ChangedSlots();

        Equipment newEquipment = newSlot.GetEquipment();
        if (newEquipment != null) newEquipment.ChangedSlots();

        //send notification to the inventory manager
        InventoryManager.Instance.ChangedSlots(oldEquipment);
        InventoryManager.Instance.ChangedSlots(newEquipment);


        //equip/unequip
        if(newEquipment != null && oldEquipment != null)
        {
            //Debug.Log("swapped 2 equipment items");
        }
        else if(newEquipment == null && oldEquipment == null)
        {
            //Debug.Log("swapped 2 backpack items");
        }
        else
        {
            //Debug.Log("swapped equipment and backpack items");
            ItemInstance item1 = oldSlot.GetItem().GetInstance();
            ItemInstance item2 = newSlot.GetItem().GetInstance();

            if (item1 != null)
            {
                if (item1.isEquipped()) item1.Unequip();
                else item1.Equip();
            }

            if(item2 != null)
            {
                if (item2.isEquipped()) item2.Unequip();
                else item2.Equip();
            }
        }


    }
}

