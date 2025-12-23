using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class Slot : MonoBehaviour, IDropHandler
{
    public int slotNum;
    public Item item;
    public Image skillImage;
    public GameObject nowItem;
    public ItemDragHandler itemUI;
    public bool isEquipmentSlot = false;

    public void UpdateSlotUI()
    {
        nowItem = Instantiate(itemUI.gameObject, transform);
        nowItem.GetComponent<ItemDragHandler>().UpdateItem(item, slotNum);
    }

    public void RemoveSlot()
    {
        item = null;
        Destroy(nowItem);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            if (eventData.pointerDrag.tag != "IgnoreDrag")
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("MainCanvas");
                if (eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemType == ItemType.Equipment)
                {
                    ItemDragHandler handler = eventData.pointerDrag.GetComponent<ItemDragHandler>();
                    if (isEquipmentSlot)
                    {
                        if ((handler.item.itemName.Contains("투구") && slotNum == 0)
                        || (handler.item.itemName.Contains("갑옷") && slotNum == 1)
                        || (handler.item.itemName.Contains("신발") && slotNum == 2)
                        || (handler.item.itemName.Contains("검") && slotNum == 3)
                        || (handler.item.itemName.Contains("반지") && slotNum == 4)
                        || (handler.item.itemName.Contains("목걸이") && slotNum == 5))
                        {
                            ItemDragHandler prevHandler = canvas.GetComponent<InventoryUI>().equipmentSlots[slotNum].transform.GetComponentInChildren<ItemDragHandler>(); //놓을 곳 handler 가져오기
                            Item prevItem = PlayerInfo.Instance.equipmentController.equipments[slotNum];//놓을 곳에 있던 원래 아이템
                            int prevSlot = handler.slotNum; //옮기기 시작했던 아이템 슬롯

                            eventData.pointerDrag.transform.SetParent(transform);
                            eventData.pointerDrag.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;

                            item = handler.item;
                            PlayerInfo.Instance.equipmentController.equipments[slotNum] = item;
                            eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum = slotNum;
                            if (prevItem.itemType == ItemType.None)
                            {
                                PlayerInfo.Instance.inventoryController.items[prevSlot] = new Item();
                            }
                            else
                            {
                                prevHandler.transform.SetParent(canvas.GetComponent<InventoryUI>().slots[prevSlot].transform);
                                prevHandler.transform.GetComponent<RectTransform>().position = canvas.GetComponent<InventoryUI>().slots[prevSlot].transform.GetComponent<RectTransform>().position;
                                PlayerInfo.Instance.inventoryController.items[prevSlot] = prevItem;
                                prevHandler.GetComponent<ItemDragHandler>().slotNum = prevSlot;
                            }
                            PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
                        }
                    }
                    else
                    {
                        ItemDragHandler prevHandler = canvas.GetComponent<InventoryUI>().slots[slotNum].transform.GetComponentInChildren<ItemDragHandler>(); //놓을 곳 handler 가져오기
                        Item prevItem = PlayerInfo.Instance.inventoryController.items[slotNum];//놓을 곳에 있던 원래 아이템
                        int prevSlot = handler.slotNum; //옮기기 시작했던 아이템 슬롯

                        if(eventData.pointerDrag.GetComponent<ItemDragHandler>().item == PlayerInfo.Instance.inventoryController.items[prevSlot])
                        {
                            prevHandler = canvas.GetComponent<InventoryUI>().slots[slotNum].transform.GetComponentInChildren<ItemDragHandler>();
                            prevItem = PlayerInfo.Instance.inventoryController.items[slotNum];
                            prevSlot = eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum;

                            eventData.pointerDrag.transform.SetParent(transform);
                            eventData.pointerDrag.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;

                            if (PlayerInfo.Instance.inventoryController.items[slotNum].itemType == ItemType.None)
                            {
                                PlayerInfo.Instance.inventoryController.items[prevSlot] = new Item();
                            }
                            else
                            {
                                prevHandler.transform.SetParent(canvas.GetComponent<InventoryUI>().slots[prevSlot].transform);
                                prevHandler.transform.GetComponent<RectTransform>().position = canvas.GetComponent<InventoryUI>().slots[prevSlot].transform.GetComponent<RectTransform>().position;
                                PlayerInfo.Instance.inventoryController.items[prevSlot] = prevItem;
                                prevHandler.GetComponent<ItemDragHandler>().slotNum = prevSlot;
                            }

                            eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum = slotNum;
                            item = eventData.pointerDrag.GetComponent<ItemDragHandler>().item;
                            PlayerInfo.Instance.inventoryController.items[slotNum] = item;
                        }
                        else
                        {
                            if (prevItem.itemType == ItemType.Equipment)
                            {
                                if ((prevItem.itemName.Contains("투구") && eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemName.Contains("투구"))
                                || (prevItem.itemName.Contains("갑옷") && eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemName.Contains("갑옷"))
                                || (prevItem.itemName.Contains("신발") && eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemName.Contains("신발"))
                                || (prevItem.itemName.Contains("검") && eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemName.Contains("검"))
                                || (prevItem.itemName.Contains("반지") && eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemName.Contains("반지"))
                                || (prevItem.itemName.Contains("목걸이") && eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemName.Contains("목걸이")))
                                {
                                    //교체
                                    eventData.pointerDrag.transform.SetParent(transform);
                                    eventData.pointerDrag.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;
                                    item = handler.item;
                                    PlayerInfo.Instance.inventoryController.items[slotNum] = item;
                                    eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum = slotNum;

                                    prevHandler.transform.SetParent(canvas.GetComponent<InventoryUI>().equipmentSlots[prevSlot].transform);
                                    prevHandler.transform.GetComponent<RectTransform>().position = canvas.GetComponent<InventoryUI>().equipmentSlots[prevSlot].transform.GetComponent<RectTransform>().position;
                                    PlayerInfo.Instance.equipmentController.equipments[prevSlot] = prevItem;
                                    prevHandler.GetComponent<ItemDragHandler>().slotNum = prevSlot;
                                }
                            }
                            else if (prevItem.itemType == ItemType.None)
                            {
                                eventData.pointerDrag.transform.SetParent(transform);
                                eventData.pointerDrag.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;

                                item = handler.item;
                                PlayerInfo.Instance.inventoryController.items[slotNum] = item;
                                eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum = slotNum;

                                PlayerInfo.Instance.equipmentController.equipments[prevSlot] = new Item();
                            }
                            else
                            {
                                eventData.pointerDrag.transform.SetParent(canvas.GetComponent<InventoryUI>().equipmentSlots[prevSlot].transform);
                                eventData.pointerDrag.GetComponent<RectTransform>().position = canvas.GetComponent<InventoryUI>().equipmentSlots[prevSlot].transform.GetComponent<RectTransform>().position;
                            }
                        }
                        PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
                    }
                }
                else if (eventData.pointerDrag.GetComponent<ItemDragHandler>().item.itemType != ItemType.None)
                {
                    ItemDragHandler prevHandler = canvas.GetComponent<InventoryUI>().slots[slotNum].transform.GetComponentInChildren<ItemDragHandler>();
                    Item prevItem = PlayerInfo.Instance.inventoryController.items[slotNum];
                    int prevSlot = eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum;

                    if (isEquipmentSlot)
                    {
                        prevHandler = eventData.pointerDrag.GetComponent<ItemDragHandler>();
                        prevItem = eventData.pointerDrag.GetComponent<ItemDragHandler>().item;
                        prevSlot = eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum;

                        eventData.pointerDrag.transform.SetParent(canvas.GetComponent<InventoryUI>().slots[prevSlot].transform);
                        eventData.pointerDrag.GetComponent<RectTransform>().position = canvas.GetComponent<InventoryUI>().slots[prevSlot].transform.GetComponent<RectTransform>().position;

                        PlayerInfo.Instance.inventoryController.items[prevSlot] = prevItem;
                    }
                    else
                    {
                        prevHandler = canvas.GetComponent<InventoryUI>().slots[slotNum].transform.GetComponentInChildren<ItemDragHandler>();
                        prevItem = PlayerInfo.Instance.inventoryController.items[slotNum];
                        prevSlot = eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum;

                        eventData.pointerDrag.transform.SetParent(transform);
                        eventData.pointerDrag.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;

                        if (PlayerInfo.Instance.inventoryController.items[slotNum].itemType == ItemType.None)
                        {
                            PlayerInfo.Instance.inventoryController.items[prevSlot] = new Item();
                        }
                        else
                        {
                            prevHandler.transform.SetParent(canvas.GetComponent<InventoryUI>().slots[prevSlot].transform);
                            prevHandler.transform.GetComponent<RectTransform>().position = canvas.GetComponent<InventoryUI>().slots[prevSlot].transform.GetComponent<RectTransform>().position;
                            PlayerInfo.Instance.inventoryController.items[prevSlot] = prevItem;
                            prevHandler.GetComponent<ItemDragHandler>().slotNum = prevSlot;
                            
                        }

                        eventData.pointerDrag.GetComponent<ItemDragHandler>().slotNum = slotNum;
                        item = eventData.pointerDrag.GetComponent<ItemDragHandler>().item;
                        PlayerInfo.Instance.inventoryController.items[slotNum] = item;
                    }
                    PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
                }
                SoundManager.Instance.AudioInEvent("UI_ItemMove");
                PlayerInfo.Instance.statusController.UpdateStatus();
                GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<InventoryUI>().UpdateDetail();
                GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<StatusUI>().UpdateUI();
            }
        }
    }
}
