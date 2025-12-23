using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public int slotCount = 63;

    public delegate void OnChangeItem();
    public OnChangeItem onChangeItem;

    public float width;
    public float height;

    public Canvas canvas;
    public GameObject windowObj;
    public DescriptionWindow descWindow;
    public QuestController questController;

    public List<Item> items; //

    public void OnUpdate()
    {
        if (GameObject.FindGameObjectWithTag("MainCanvas") != null && canvas == null) 
        {
            canvas = GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<Canvas>();
            windowObj = canvas.transform.Find("DescriptionWindow").gameObject;
            descWindow = windowObj.GetComponent<DescriptionWindow>();

            width = canvas.GetComponent<RectTransform>().sizeDelta.x;
            height = canvas.GetComponent<RectTransform>().sizeDelta.y;
            questController = GetComponent<QuestController>();

            onChangeItem.Invoke();
        }

        if (!(UIManager.Instance.activeEsc || UIManager.Instance.activeSetting))
        {
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.QUICKSLOT1])) UseItem(0);
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.QUICKSLOT2])) UseItem(1);
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.QUICKSLOT3])) UseItem(2);
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.QUICKSLOT4])) UseItem(3);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            FieldItems fieldItems = other.GetComponent<FieldItems>();
            if (AddItem(fieldItems.GetItem())) //인벤토리에 성공적으로 아이템 추가했다면
            {
                SoundManager.Instance.AudioInEvent("UI_ItemPickup");
                fieldItems.DestroyItem();
            }
        }
    }

    public void UseItem(int index)
    {
        if (items[index] != null)
        {
            bool isUse = items[index].Use();
            if (isUse)
            {
                RemoveItem(index);
            }
        }
    }

    public bool AddItem(Item _item)
    {
        if (items[items.Count - 1] != null)
        {
            bool isSameItem = false;
            bool isEquipment = false;

            foreach (Quest _quest in questController.acceptedQuest)
            {
                if(_quest.process == QuestProcessing.Processing)
                {
                    for (int i = 0; i < _quest.requiredItem.Length; i++)
                    {
                        if (_quest.requiredItem[i].itemName == _item.itemName)
                        {
                            _quest.itemAmount[i] += _item.itemAmount;
                        }
                    }
                }
            }
            questController.CheckingQuestCompletion();

            for(int i = 0; i < items.Count; i++)
            {
                if(items[i] != null)
                {
                    if(items[i].itemType == ItemType.Equipment)
                    {
                        if(items[i].itemName == _item.itemName)
                        {
                            isEquipment = true;
                            break;
                        }
                    }
                    else if(items[i].itemType != ItemType.None)
                    {
                        if (items[i].itemName == _item.itemName)
                        {
                            isSameItem = true;
                            items[i].itemAmount += _item.itemAmount;
                            break;
                        }
                    }
                }
            }

            if (isEquipment)
            {
                for(int i = 0; i < items.Count; i++)
                {
                    if(items[i].itemType == ItemType.None)
                    {
                        items[i] = _item; 
                        break;
                    }
                }
            }

            if (!isSameItem && !isEquipment)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i] != null)
                    {
                        if (items[i].itemType == ItemType.None)
                        {
                            items[i] = _item;
                            break;
                        }
                    }
                    else
                    {
                        items[i] = _item;
                        break;
                    }
                }
            }
            if(onChangeItem != null) onChangeItem.Invoke();
            return true;
        }
        return false;
    }

    public Item FindItem(string _name)
    {
        foreach(var _item in items)
        {
            if (_item.itemName == _name) return _item;
        }
        return null;
    }

    public void SubtractItem(string _name, int _amount)
    {
        int i = 0;
        foreach (var _item in items)
        {
            if (_item.itemName == _name)
            {
                _item.itemAmount -= _amount;
                if (_item.itemAmount == 0) RemoveItem(i);
            }
            i++;
        }
    }

    public void RemoveItem(int _index)
    {
        if (items[_index].itemAmount > 1) items[_index].itemAmount--;
        else
        {
            items[_index] = null;
            descWindow.gameObject.SetActive(false);
        }
        onChangeItem.Invoke();
    }
}
