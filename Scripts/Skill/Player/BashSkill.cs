using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BashSkill : Skill, IUpdatable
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
    [SerializeField] GameObject hitPoint;
    [SerializeField] GameObject pos;
    bool cooldownStart;
    public float power;
    Rigidbody rigid;

    public override bool Init()
    {
        if (canUseSkill)
        {
            rigid = PlayerInfo.Instance.GetComponent<Rigidbody>();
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
        Quaternion dir = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0);
        PlayerInfo.Instance.transform.eulerAngles = dir.eulerAngles;
        GameObject eff = Instantiate(skillObj, pos.transform.position, pos.transform.rotation, null);
        PlayerInfo.Instance.canTurn = false;
        PlayerInfo.Instance.canMove = false;
        float time = 0f;
        while (time <= 0.2f)
        {
            //if (!Physics.Raycast(PlayerInfo.Instance.transform.position + Vector3.up * 0.5f, PlayerInfo.Instance.transform.forward, 0.8f))
                //rigid.velocity = PlayerInfo.Instance.transform.forward * power;
                PlayerInfo.Instance.transform.Translate(Vector3.forward * power * Time.deltaTime);
            hitPoint.SetActive(true);
            time += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);
        hitPoint.SetActive(false);
        rigid.velocity = Vector3.zero;
        PlayerInfo.Instance.canAttack = true;
        PlayerInfo.Instance.canTurn = (Input.GetKeyDown(KeySetting.keys[KeyAction.FORWARD]) || Input.GetKeyDown(KeySetting.keys[KeyAction.BACKWARD]) || Input.GetKeyDown(KeySetting.keys[KeyAction.LEFT]) || Input.GetKeyDown(KeySetting.keys[KeyAction.RIGHT]));
        PlayerInfo.Instance.canMove = true;
        skillController.canMove = true;
        skillController.canUseOther = true;
        Destroy(eff, 5);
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
