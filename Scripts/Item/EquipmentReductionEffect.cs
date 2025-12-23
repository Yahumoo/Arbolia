using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemEffect/Equipment/EquipmentReductionEffect")]
public class EquipmentReductionEffect : ItemEffect
{
    public float amount = 0;
    public ADDITION addition;
    public override bool ExecuteRole()
    {
        PlayerInfo.Instance.equipmentController.DecreaseAmount(addition, amount);
        PlayerInfo.Instance.statusController.UpdateStatus();
        PlayerInfo.Instance.statusController.statusUI.UpdateUI();
        return true;
    }
}