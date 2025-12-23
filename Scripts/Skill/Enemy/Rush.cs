using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rush : Skill, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public float rushSpeed;
    bool isSkillEnd;
    bool canTurn;

    public override bool Init()
    {
        skillType = 1;
        GetComponent<EnemyInfo>().damage = damage;
        return true;
    }

    private void Start()
    {
        
    }

    public void OnUpdate()
    {
        if (canTurn)
        {
            GetComponent<BossController>().tempRotation.transform.LookAt(GetComponent<BossController>().player.transform);
            GetComponent<BossController>().targetRotation = Quaternion.Euler(new Vector3(0, GetComponent<BossController>().tempRotation.transform.eulerAngles.y, 0));
        }
    }

    public override bool UseSkill()
    {
        canTurn = true;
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

    public void ReadyToRush()
    {
        GetComponent<Rigidbody>().velocity = transform.forward * rushSpeed;
    }

    public void FixRotation() 
    {
        canTurn = false;
    }

    public void RushEnd()
    {
        isSkillEnd = true;
    }
}
