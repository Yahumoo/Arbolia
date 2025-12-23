using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DescriptionWindowController : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    public DescriptionWindow descriptionWindow;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (GetComponentInChildren<ItemDragHandler>() != null)
        {
            if (GetComponentInChildren<ItemDragHandler>().item.itemType != ItemType.None)
            {
                descriptionWindow.gameObject.SetActive(true);
                descriptionWindow.UpdateUI(GetComponentInChildren<ItemDragHandler>().item);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        descriptionWindow.gameObject.SetActive(false);
    }
}
