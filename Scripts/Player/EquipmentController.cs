using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ADDITION
{
    HP,
    DEF,
    ATK,
    SPD,
    CRITPROB,
    CRITPERCENT
}

public class EquipmentController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    [HideInInspector] public float hpAddition;
    [HideInInspector] public float defAddition;
    [HideInInspector] public float atkAddition;
    [HideInInspector] public float spdAddition;
    [HideInInspector] public float critProbAddition;
    [HideInInspector] public float critPercentAddition;

    public List<Item> equipments; //투구, 상의, 신발, 목걸이, 반지 각각 1개씩

    QuestController questController;

    // Start is called before the first frame update
    void Start()
    {
        questController = GetComponent<QuestController>();
    }

    public void OnUpdate()
    {

    }

    public void AddAmount(ADDITION addition, float amount)
    {
        switch (addition)
        {
            case ADDITION.HP:
                hpAddition += amount;
                break;
            case ADDITION.DEF:
                defAddition += amount;
                break;
            case ADDITION.ATK:
                atkAddition += amount;
                break;
            case ADDITION.SPD:
                spdAddition += amount;
                break;
            case ADDITION.CRITPROB:
                critProbAddition += amount;
                break;
            case ADDITION.CRITPERCENT:
                critPercentAddition += amount;
                break;
        }
    }

    public void DecreaseAmount(ADDITION addition, float amount)
    {
        switch (addition)
        {
            case ADDITION.HP:
                hpAddition -= amount;
                break;
            case ADDITION.DEF:
                defAddition -= amount;
                break;
            case ADDITION.ATK:
                atkAddition -= amount;
                break;
            case ADDITION.SPD:
                spdAddition -= amount;
                break;
            case ADDITION.CRITPROB:
                critProbAddition -= amount;
                break;
            case ADDITION.CRITPERCENT:
                critPercentAddition -= amount;
                break;
        }
    }

    public bool EquipItem(Item _item, int prevIndex)
    {
        if (equipments[equipments.Count - 1] != null)
        {
            for (int i = 0; i < equipments.Count; i++)
            {
                if ((_item.itemName.Contains("투구") && i == 0)
                || (_item.itemName.Contains("갑옷") && i == 1)
                || (_item.itemName.Contains("신발") && i == 2)
                || (_item.itemName.Contains("검") && i == 3)
                || (_item.itemName.Contains("반지") && i == 4)
                || (_item.itemName.Contains("목걸이") && i == 5))
                {
                    if (equipments[i].itemType == ItemType.Equipment)
                    {
                        Debug.Log("1");
                        Item prevItem = equipments[i];
                        equipments[i] = _item;
                        PlayerInfo.Instance.inventoryController.items[prevIndex] = prevItem;
                        prevItem.Use();
                        break;
                    }
                    else
                    {
                        Debug.Log("2");
                        equipments[i] = _item;
                        PlayerInfo.Instance.inventoryController.items[prevIndex] = new Item();
                        break;
                    }
                }
            }
            if(_item.itemName.Contains("투구") || _item.itemName.Contains("갑옷") || _item.itemName.Contains("신발"))
            {
                SoundManager.Instance.AudioInEvent("UI_ArmorEquip");
            }
            else if(_item.itemName.Contains("검"))
            {
                SoundManager.Instance.AudioInEvent("UI_WeaponEquip");
            }
            else if(_item.itemName.Contains("반지") || _item.itemName.Contains("목걸이"))
            {
                SoundManager.Instance.AudioInEvent("UI_DecorationEquip");
            }
            if (PlayerInfo.Instance.inventoryController.onChangeItem != null) PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
            return true;
        }
        return false;
    }

    public void DetachItem(Item _item)
    {
        for (int i = 0; i < equipments.Count; i++)
        {
            if (equipments[i] != null)
            {
                if (equipments[i].itemType == ItemType.Equipment)
                {
                    if (_item.itemName == equipments[i].itemName)
                    {
                        PlayerInfo.Instance.inventoryController.AddItem(_item);
                        equipments[i] = new Item();
                        break;
                    }
                }
            }
        }
        if (_item.itemName.Contains("투구") || _item.itemName.Contains("갑옷") || _item.itemName.Contains("신발"))
        {
            SoundManager.Instance.AudioInEvent("UI_ArmorEquip");
        }
        else if (_item.itemName.Contains("검"))
        {
            SoundManager.Instance.AudioInEvent("UI_WeaponEquip");
        }
        else if (_item.itemName.Contains("반지") || _item.itemName.Contains("목걸이"))
        {
            SoundManager.Instance.AudioInEvent("UI_DecorationEquip");
        }
        if (PlayerInfo.Instance.inventoryController.onChangeItem != null) PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
    }

    public void RemoveItem(int _index)
    {
        if (equipments[_index].itemAmount > 1) equipments[_index].itemAmount--;
        else
        {
            equipments[_index] = null;
            PlayerInfo.Instance.inventoryController.descWindow.gameObject.SetActive(false);
        }
        PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
    }
}
