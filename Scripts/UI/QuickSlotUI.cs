using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuickSlotUI : MonoBehaviour
{
    public Slot[] slots;
    public Transform slotHolder;

    InventoryController inventory;

    private void Start()
    {
        inventory = PlayerInfo.Instance.inventoryController;
        slots = slotHolder.GetComponentsInChildren<Slot>();
        inventory.onChangeItem += RedrawSlotUI;

        int i = 0;
        foreach (Slot _slot in slots)
        {
            _slot.slotNum = i;
            i++;
        }

        inventory.onChangeItem.Invoke();
    }

    void RedrawSlotUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].RemoveSlot();
            if (inventory.items[i] != null)
            {
                if (inventory.items[i].itemType != ItemType.None)
                {
                    slots[i].item = inventory.items[i];
                    slots[i].UpdateSlotUI();
                }
            }
        }
    }
}
