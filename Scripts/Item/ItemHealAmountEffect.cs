using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemEffect/Consumable/HealAmount")]
public class ItemHealAmountEffect : ItemEffect
{
    public int healingPoint = 0;
    [SerializeField] bool isInstant;
    public override bool ExecuteRole()
    {
        PlayerInfo.Instance.UseHpPotion(healingPoint, isInstant);
        return true;
    }
}

