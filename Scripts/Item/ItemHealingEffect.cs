using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemEffect/Consumable/HealEffect")]
public class ItemHealingEffect : ItemEffect
{
    public GameObject effect;

    public override bool ExecuteRole()
    {
        Instantiate(effect, PlayerInfo.Instance.transform.position, PlayerInfo.Instance.transform.rotation, PlayerInfo.Instance.transform);
        return true;
    }
}
