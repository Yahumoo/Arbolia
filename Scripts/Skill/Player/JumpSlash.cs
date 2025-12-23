using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpSlash : Skill, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public bool forceRotatePlayer;
    public bool forceStopPlayer;
    public bool canUseSkill;

    AnimationController animCon;
    SkillController skillController;
    [SerializeField] GameObject slashEffObj;
    [SerializeField] GameObject hitPoint;
    [SerializeField] GameObject pos;
    bool cooldownStart;

    public override bool Init()
    {
        if (canUseSkill && !PlayerInfo.Instance.isAttack)
        {
            curtime = cooltime;
            PlayerInfo.Instance.canAttack = false;
            PlayerInfo.Instance.canTurn = false;
            PlayerInfo.Instance.canMove = false;
            animCon = GetComponentInParent<AnimationController>();
            skillController = GetComponentInParent<SkillController>();
            skillController.canMove = false;
            skillController.canUseOther = false;
            canUseSkill = false;
            animCon.SetInteger("SkillType", skillType);
            animCon.SetTrigger("isUsingSkill");
            cooldownStart = true;
            StartCoroutine(StartSlash());
            return true;
        }
        return false;
    }

    public override bool OnSkillEnd()
    {
        return false;
    }

    public override bool UseSkill()
    {
        return false;
    }

    IEnumerator StartSlash()
    {
        yield return new WaitForSeconds(0.58f);
        GameObject _t = Instantiate(slashEffObj, pos.transform.position, pos.transform.rotation, pos.transform);
        Destroy(_t, 5);
        yield return new WaitForSeconds(0.07f);
        hitPoint.SetActive(true);
        yield return new WaitForSeconds(0.26f);
        hitPoint.SetActive(false);
        yield return new WaitForSeconds(0.7f);
        PlayerInfo.Instance.canAttack = true;
        PlayerInfo.Instance.canTurn = true;
        PlayerInfo.Instance.canMove = true;
        skillController.canMove = true;
        skillController.canUseOther = true;
    }

    private void Start()
    {
        
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        if(curtime > 0)
        {
            if(cooldownStart) curtime -= Time.deltaTime;
        }
        else
        {
            curtime = 0;
            canUseSkill = true;
            cooldownStart = false;
        }
    }
}
