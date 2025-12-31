using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class TooltipManager : MonoBehaviour
{
    //allows outside classes to not need their own reference to this manager
    public static TooltipManager Instance;

    public GameObject tooltipPanel;
    public Vector3 offset;

    public TMP_Text nameText;
    public TMP_Text descriptionText;

    void Awake()
    {
        Instance = this;
        tooltipPanel.SetActive(false);
        offset = new Vector3(20, 0, 0);
    }

    void Update()
    {
        //for the tooltip panel to follow the mouse pointer
        if (tooltipPanel.activeSelf)
        {
            tooltipPanel.transform.position = Input.mousePosition + offset;
        }
    }

    public void ShowTooltip(ItemInstance item)
    {
        tooltipPanel.SetActive(true);

        if(item == null)
        {
            Debug.LogWarning("item instance is null");
            return;
        }

        nameText.text = item.displayName;
        descriptionText.text = item.description;
    }

    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }
}
