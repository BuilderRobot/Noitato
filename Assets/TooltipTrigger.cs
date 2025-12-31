using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private ItemInstance item;

    public void UpdateItem()
    {
        item = gameObject.GetComponent<InventoryItem>().GetInstance();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("pointer hovered");

        UpdateItem();

        if (item == null)
        {
            Debug.Log("no item");
            return;
        }
        
        TooltipManager.Instance.ShowTooltip(item);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipManager.Instance.HideTooltip();
    }
}
