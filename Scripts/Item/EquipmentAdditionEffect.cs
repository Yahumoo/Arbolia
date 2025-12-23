using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemEffect/Equipment/EquipmentAdditionEffect")]
public class EquipmentAdditionEffect : ItemEffect
{
    public float amount = 0;
    public ADDITION addition;
    public override bool ExecuteRole()
    {
        PlayerInfo.Instance.equipmentController.AddAmount(addition, amount);
        PlayerInfo.Instance.statusController.UpdateStatus();
        PlayerInfo.Instance.statusController.statusUI.UpdateUI();
        return true;
    }
}
