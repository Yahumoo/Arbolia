using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : Singleton<InventoryUI>, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public GameObject inventoryPanel;
    public GameObject equipmentPanel;

    public Slot[] slots;
    public Slot[] equipmentSlots;
    DescriptionWindow description;
    public Transform slotHolder;
    public Transform equipmentSlotHolder;

    public TextMeshProUGUI[] detailValues;

    InventoryController inventory;
    EquipmentController equipmentController;

    private void Start()
    {
        inventory = PlayerInfo.Instance.inventoryController;
        equipmentController = PlayerInfo.Instance.equipmentController;
        slots = slotHolder.GetComponentsInChildren<Slot>();
        equipmentSlots = equipmentSlotHolder.GetComponentsInChildren<Slot>();
        inventoryPanel.SetActive(UIManager.Instance.activeInventory);
        equipmentPanel.SetActive(UIManager.Instance.activeInventory);
        inventory.onChangeItem += RedrawSlotUI;

        for(int i = 0; i < slots.Length; i++)
        {
            slots[i].slotNum = i;
        }

        for(int k = 0; k < equipmentSlots.Length; k++)
        {
            equipmentSlots[k].slotNum = k;
        }
        
    }

    public void OnUpdate()
    {
        if (!(UIManager.Instance.activeEsc || UIManager.Instance.activeSetting))
        {
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.INVENTORY_UI]))
            {
                if (!PlayerInfo.Instance.questController.isTalking) InventoryControl();
            }
            if (PlayerInfo.Instance.questController.isTalking)
            {
                UIManager.Instance.activeInventory = false;
                inventoryPanel.SetActive(false);
                equipmentPanel.SetActive(false);
                inventory.windowObj.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                PlayerInfo.Instance.freeLookCam.m_XAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity;
                PlayerInfo.Instance.freeLookCam.m_YAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity / 150f;
                PlayerInfo.Instance.canAttack = false;
            }
        }
    }

    void RedrawSlotUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].RemoveSlot();
            if(inventory.items[i] != null)
            {
                if (inventory.items[i].itemType != ItemType.None)
                {
                    slots[i].item = inventory.items[i];
                    slots[i].item.isEquip = false;
                    slots[i].UpdateSlotUI();
                }
            }
        }

        for(int i = 0; i < equipmentSlots.Length; i++)
        {
            equipmentSlots[i].RemoveSlot();
            if (equipmentController.equipments[i] != null)
            {
                if (equipmentController.equipments[i].itemType != ItemType.None)
                {
                    equipmentSlots[i].item = equipmentController.equipments[i];
                    equipmentSlots[i].item.isEquip = true;
                    equipmentSlots[i].UpdateSlotUI();
                }
            }
        }
        UpdateDetail();
    }

    public void InventoryControl()
    {
        UIManager.Instance.activeInventory = !UIManager.Instance.activeInventory;
        inventoryPanel.SetActive(UIManager.Instance.activeInventory);
        equipmentPanel.SetActive(UIManager.Instance.activeInventory);
        UpdateDetail();

        if (UIManager.Instance.activeInventory == false) inventory.windowObj.SetActive(false);
    }
    
    public void DetailControl(GameObject detailUI)
    {
        detailUI.SetActive(!detailUI.activeSelf);
        UpdateDetail();
    }

    public void UpdateDetail()
    {
        ArrayList init = new ArrayList()
        {
            PlayerInfo.Instance.maxHealth,
            PlayerInfo.Instance.defAmount,
            PlayerInfo.Instance.initDamage,
            PlayerInfo.Instance.spdAmount,
            PlayerInfo.Instance.criticalProb,
            PlayerInfo.Instance.criticalPercent
        };

        ArrayList add = new ArrayList()
        {
            PlayerInfo.Instance.equipmentController.hpAddition,
            PlayerInfo.Instance.equipmentController.defAddition,
            PlayerInfo.Instance.equipmentController.atkAddition,
            PlayerInfo.Instance.equipmentController.spdAddition,
            PlayerInfo.Instance.equipmentController.critProbAddition,
            PlayerInfo.Instance.equipmentController.critPercentAddition
        };

        for (int i = 0; i < detailValues.Length; i++)
        {
            detailValues[i].text = ((float)init[i] + (float)add[i]).ToString() + " (" + init[i].ToString() + " +" + add[i].ToString() + ")";
        }
    }
}
