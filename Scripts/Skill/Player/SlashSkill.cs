using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashSkill : Skill, IUpdatable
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
    [SerializeField] GameObject skillObj;
    [SerializeField] GameObject pos;
    bool cooldownStart;

    public override bool Init()
    {
        if (canUseSkill)
        {
            curtime = cooltime;
            PlayerInfo.Instance.canTurn = false;
            PlayerInfo.Instance.canMove = false;
            animCon = GetComponentInParent<AnimationController>();
            skillController = GetComponentInParent<SkillController>();
            skillController.canMove = false;
            skillController.canUseOther = false;
            canUseSkill = false;
            animCon.SetInteger("SkillType", skillType);
            animCon.SetTrigger("isUsingSkill");
            StartCoroutine(AfterStartSkill());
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

    IEnumerator AfterStartSkill()
    {
        yield return new WaitForSeconds(0.4f);
        Instantiate(skillObj, pos.transform.position, pos.transform.rotation, null);
        yield return new WaitForSeconds(0.2f);
        PlayerInfo.Instance.canTurn = true;
        PlayerInfo.Instance.canMove = true;
        skillController.canMove = true;
        skillController.canUseOther = true;
        cooldownStart = true;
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
