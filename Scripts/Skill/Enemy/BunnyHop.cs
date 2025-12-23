using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BunnyHop : Skill
{
    bool isSkillEnd;

    public override bool Init()
    {
        skillType = 2;
        GetComponent<EnemyInfo>().damage = damage;
        return true;
    }

    public override bool UseSkill()
    {
        return true;
    }

    public override bool OnSkillEnd()
    {
        if (isSkillEnd)
        {
            isSkillEnd = false;
            return true;
        }
        else return false;
    }

    public void jumpStart()
    {
        GetComponent<CapsuleCollider>().enabled = false;
    }

    public void jumpEnd()
    {
        GetComponent<CapsuleCollider>().enabled = true;
    }

    public void BunnyHopEnd()
    {
        isSkillEnd = true;
    }

    public void UpdateRotation()
    {
        GetComponent<BossController>().tempRotation.transform.LookAt(GetComponent<BossController>().player.transform);
        GetComponent<BossController>().targetRotation = Quaternion.Euler(new Vector3(0, GetComponent<BossController>().tempRotation.transform.eulerAngles.y, 0));
    }
}
