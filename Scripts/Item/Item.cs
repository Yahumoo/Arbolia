using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    None,
    Equipment,
    Consumables,
    Etc,
    Skill
}

[System.Serializable]
public class Item
{
    public ItemType itemType;
    public string itemName;
    public string itemDescription;
    public Sprite itemImage;
    public int itemAmount;
    public bool isEquip = false;
    public bool canCreate = false;
    public List<ItemEffect> effects;

    public bool Use()
    {
        bool isUsed = false;

        if(itemType != ItemType.Equipment)
        {
            foreach (ItemEffect effect in effects)
            {
                isUsed = effect.ExecuteRole();
            }
        }
        else
        {
            if (isEquip) effects[0].ExecuteRole();
            else effects[1].ExecuteRole();
        }
        PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
        return isUsed;
    }
}
