using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public float attackRange;
    public float maxSkillRange;

    public float speed;
    public float damage;
    public float attackCooltime;
    float attackCurtime;
    public int damageCount = 0;
    public int effectCount = 0;

    public int attackType;

    public Transform tempRotation;
    public Quaternion targetRotation;
    public PlayerInfo player;
    EnemyInfo myInfo;
    public Animator horseAnim;

    public HitPoint[] points; //0: 뒷발, 1: 앞발
    public GameObject[] effects;

    //Skill
    public List<Skill> skills = new List<Skill>();

    public Skill nowSkill;
    public bool isSkillSet;
    public bool usingSkill;
    public bool canMove;
    public float skillCooltime;
    public float skillCurtime;

    //Prediction
    public List<GameObject> indicators = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        myInfo = GetComponent<EnemyInfo>();
        tempRotation = transform.Find("TempRotation").GetComponent<Transform>();
        skillCurtime = skillCooltime;
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        if(player == null) player = PlayerInfo.Instance;
        bool isDead = myInfo.state == EnemyState.Dead;
        CheckDeath();
        if (myInfo.state != EnemyState.Dead)
        {
            CheckSkillEnd();
            Attack();
            Move();
        }
        if(isDead != (myInfo.state == EnemyState.Dead))
        {
            horseAnim.SetBool("isMove", false);
            horseAnim.SetBool("isRush", false);
            foreach (var obj in points)
            {
                obj.gameObject.SetActive(false);
            }
            SoundManager.Instance.FadeOutAppliedSound("BGM_Boss_LOOP");
        }
    }

    public void CheckDeath()
    {
        if (myInfo.health <= 0)
        {
            myInfo.state = EnemyState.Dead;
            horseAnim.SetBool("isDeath", true);
        }
    }

    public void Attack()
    {
        if(myInfo.state == EnemyState.Alive && !myInfo.isStop)
        {
            if (skillCurtime <= 0) //스킬
            {
                if (!isSkillSet)
                {
                    isSkillSet = true;
                    nowSkill = skills[Random.Range(0, skills.Count)];
                    nowSkill.Init();
                }

                usingSkill = true;
                canMove = false;

                horseAnim.SetBool("isUsingSkill", true);
                horseAnim.SetInteger("skillType", (int)nowSkill.skillType);
            }
            else //일반 공격
            {
                if (!usingSkill)
                {
                    if (IsPlayerInRange(attackRange))
                    {
                        attackType = Random.Range(1, 3);
                        if (attackCurtime <= 0)
                        {
                            myInfo.damage = damage;

                            tempRotation.transform.LookAt(player.transform);
                            targetRotation = Quaternion.Euler(new Vector3(0, tempRotation.transform.eulerAngles.y, 0));

                            canMove = false;
                            horseAnim.SetInteger("attackType", attackType);
                            horseAnim.SetTrigger("isAttack");

                            attackCurtime = attackCooltime;
                        }
                    }
                    else canMove = true;
                }
            }
            attackCurtime -= Time.deltaTime;
        }
    }

    public bool IsPlayerInRange(float range)
    {
        var hits = Physics.SphereCastAll(transform.position, range, transform.up, 0);
        foreach (RaycastHit hitinfo in hits)
        {
            if (hitinfo.transform.CompareTag("Player"))
            {
                return true;
            }
        }
        return false;
    }

    public void Move()
    {
        if (myInfo.state == EnemyState.Alive && !myInfo.isStop)
        {
            if (canMove)
            {
                if (!IsPlayerInRange(attackRange))
                {
                    tempRotation.transform.LookAt(player.transform);
                    targetRotation = Quaternion.Euler(new Vector3(0, tempRotation.transform.eulerAngles.y, 0));
                    transform.Translate(Vector3.forward * speed * Time.deltaTime);
                }
                horseAnim.SetBool("isMove", canMove);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 20);
            }
        }
    }

    public void CheckSkillEnd()
    {
        if (nowSkill != null)
        {
            if (nowSkill.OnSkillEnd())
            {
                nowSkill = null;
                skillCurtime = skillCooltime;

                isSkillSet = false;
                usingSkill = false;
                canMove = true;
                horseAnim.SetBool("isUsingSkill", false);
            }
        }
        if (!usingSkill) skillCurtime -= Time.deltaTime;
    }

    public void UseNowSkill()
    {
        nowSkill.UseSkill();
        skillCurtime = skillCooltime;
    }

    //----------�ִϸ��̼� �̺�Ʈ �Լ�----------
    public void SetNowDamage()
    {
        //damage = GetNowSkill().skillDamage[damageCount];
        damageCount++;
    }

    public void ResetSkillCooltime()
    {
        damageCount = 0;
        horseAnim.SetBool("isUsingSkill", false);
        attackType = Random.Range(0, 3);
        skillCurtime = skillCooltime;
    }

    public void SetCanMove()
    {
        canMove = true;
    }

    public void ShowEffect(int i)
    {
        Instantiate(effects[i], transform);
    }

    public void ActivateHitPoint(int type)
    {
        points[type].gameObject.SetActive(true);
    }

    public void DeActivateHitPoint(int type)
    {
        points[type].gameObject.SetActive(false);
    }
}
