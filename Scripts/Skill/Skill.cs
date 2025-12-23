using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Skill : MonoBehaviour
{ //스킬 제작시 가장 베이스가 되는 스크립트

    public int skillType;
    public float damage;
    public Sprite skillImage;
    public string skillName;
    public float cooltime;
    public float curtime;

    public abstract bool Init();

    public abstract bool UseSkill();

    public abstract bool OnSkillEnd();
}
