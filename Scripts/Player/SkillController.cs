using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public List<Skill> skills = new List<Skill>(4);

    public bool canMove = true; //스킬 사용중 움직임 가능 여부
    public bool canUseOther = true; //다른 스킬 사용 가능 여부

    private void Start()
    {
        
    }

    public void OnUpdate()
    {
        if (!(UIManager.Instance.activeEsc || UIManager.Instance.activeSetting))
        {
            if (canUseOther && !PlayerInfo.Instance.isAttack)
            {
                if (Input.GetKeyDown(KeySetting.keys[KeyAction.SKILL1]))
                {
                    if (skills[0] == null) return;
                    skills[0].Init();
                    GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<SkillUI>().CooldownStart(0);
                }
                else if (Input.GetKeyDown(KeySetting.keys[KeyAction.SKILL2]))
                {
                    if (skills[1] == null) return;
                    skills[1].Init();
                    GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<SkillUI>().CooldownStart(1);
                }
                else if (Input.GetKeyDown(KeySetting.keys[KeyAction.SKILL3]))
                {
                    if (skills[2] == null) return;
                    skills[2].Init();
                    GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<SkillUI>().CooldownStart(2);
                }
                else if (Input.GetKeyDown(KeySetting.keys[KeyAction.SKILL4]))
                {
                    if (skills[3] == null) return;
                    skills[3].Init();
                    GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<SkillUI>().CooldownStart(3);
                }
            }
        }
    }

    public void FindSkill(string n)
    {
        int slot = int.Parse(n.Split("_")[0]);
        string skillName = n.Split("_")[1];
        
        if(skillName == "파이어볼")
        {
            skills[slot] = PlayerInfo.Instance.GetComponentInChildren<Fireball>();
        }else if(skillName == "내려찍기")
        {
            skills[slot] = PlayerInfo.Instance.GetComponentInChildren<JumpSlash>();
        }
        else if (skillName == "신체 강화")
        {
            skills[slot] = PlayerInfo.Instance.GetComponentInChildren<BuffSkill>();
        }
        else if (skillName == "방패 밀쳐내기")
        {
            skills[slot] = PlayerInfo.Instance.GetComponentInChildren<BashSkill>();
        }
        else
        {
            return;
        }
    }
}
