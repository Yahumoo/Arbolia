using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ItemDragHandler : MonoBehaviour, IDragHandler, IPointerClickHandler, IBeginDragHandler, IEndDragHandler
{
    public Item item;
    public Image itemImage;
    public TextMeshProUGUI itemAmount;
    public int slotNum;

    Transform canvas;
    Transform PrevParent;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (item != null)
            {
                if(item.itemType == ItemType.Equipment)
                {
                    if (!item.isEquip)
                    {
                        PlayerInfo.Instance.equipmentController.EquipItem(item, slotNum);
                    }
                    else
                    {
                        PlayerInfo.Instance.equipmentController.DetachItem(item);
                    }
                    item.Use();
                }
                else
                {
                    bool isUse = item.Use();
                    if (isUse)
                    {
                        PlayerInfo.Instance.inventoryController.RemoveItem(slotNum);
                    }
                }
                PlayerInfo.Instance.statusController.UpdateStatus();
                GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<InventoryUI>().UpdateDetail();
                GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<StatusUI>().UpdateUI();
            }
        }
    }

    public void UpdateItem(Item _item, int slot)
    {
        canvas = GameObject.FindGameObjectWithTag("MainCanvas").transform;
        slotNum = slot;
        item = _item;
        itemImage.sprite = _item.itemImage;
        itemAmount.text = ShowItemAmount(_item);
    }

    string ShowItemAmount(Item _item)
    {
        string _text = "";
        if (_item.itemAmount > 1)
        {
            if (_item.itemAmount > 99)
            {
                _text = "99+";
            }
            else
            {
                _text = _item.itemAmount.ToString();
            }
        }

        return _text;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        GetComponentInParent<Slot>().item = null;
        PrevParent = transform.parent;
        transform.SetParent(canvas);
        transform.SetAsLastSibling();
        GetComponent<CanvasGroup>().blocksRaycasts = false;
        SoundManager.Instance.AudioInEvent("UI_ItemMove");
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(transform.parent == canvas)
        {
            transform.SetParent(PrevParent);
            transform.position = PrevParent.GetComponent<RectTransform>().position;
        }
        GetComponent<CanvasGroup>().blocksRaycasts = true;
        SoundManager.Instance.AudioInEvent("UI_ItemMove");
    }
}
