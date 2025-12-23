using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HighJump : Skill
{
    bool isSkillEnd;

    public override bool Init()
    {
        skillType = 3;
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

    public void HighJumpEnd()
    {
        GetComponent<Animator>().SetBool("canLand", false);
        isSkillEnd = true;
    }

    public void Jumping()
    {
        GetComponent<CapsuleCollider>().enabled = false;
        GetComponent<Rigidbody>().velocity = Vector3.up * 100f;
        StartCoroutine(LandCoroutine());
    }

    public void Landing()
    {
        GetComponent<CapsuleCollider>().enabled = true;
        GetComponent<Rigidbody>().velocity = Vector3.down * 250f;
    }

    IEnumerator LandCoroutine()
    {
        yield return new WaitForSeconds(2.5f);
        transform.position = new Vector3(0, transform.position.y, 27);
        GetComponent<Animator>().SetBool("canLand", true);
    }
}
