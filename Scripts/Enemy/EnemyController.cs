using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public float detectRadius;
    public float attackRange;

    public float applySpeed;
    public float walkSpeed;
    public float runSpeed;

    public float cooltime = 5f;
    public float curtime;
    public float attackCooltime = 3f;
    public float attackCurtime;

    public bool isDeath = false;
    [SerializeField] bool foundTarget = false;

    public GameObject hitPoint;

    GameObject tempRoation;

    Quaternion targetRotation;
    Transform nowTarget;

    EnemyInfo info;
    public Animator anim;
    public SubCanvas enemyCanvas;
    RaycastHit hitTarget;
    bool isDrop = false;
    bool isReduced = false;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        tempRoation = transform.Find("Temp_Rotation").gameObject;
        info = GetComponent<EnemyInfo>();
        
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        curtime -= Time.deltaTime;
        if (curtime < 0)
        {
            enemyCanvas.gameObject.SetActive(false);
        }

        if(info != null)
        {
            if (info.state == EnemyState.Dead)
            {
                isDeath = true;
                if (!isReduced)
                {
                    isReduced = true;
                    GetComponentInParent<MobSpawner>().mobCount--;
                }
                GetComponent<Rigidbody>().isKinematic = true;
                GetComponent<Collider>().enabled = false;
                anim.SetBool("isDeath", isDeath);
                Destroy(this.gameObject, 5);
                if (!isDrop) isDrop = GetComponent<DropItem>().Dropping();
            }
            else
            {
                var hits = Physics.SphereCastAll(transform.position, detectRadius, transform.up, 0);
                nowTarget = FindPlayer(hits);

                if (nowTarget != null)
                {
                    DetectingAttackRange(nowTarget);
                    Run();
                }
                else
                {
                    Walk();
                    curtime -= Time.deltaTime;
                }
                attackCurtime -= Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5);
                transform.Translate(Vector3.forward * applySpeed * Time.deltaTime);
            }
        }
    }

    public void GotDamage()
    {
        curtime = cooltime;
        enemyCanvas.gameObject.SetActive(true);
    }

    public Transform FindPlayer(RaycastHit[] array)
    {
        bool playerExist = false;

        foreach(RaycastHit hit in array)
        {
            if (hit.transform.GetComponent<PlayerInfo>() != null)
            {
                playerExist = true;
                hitTarget = hit;
                break;
            }
        }

        return playerExist ? hitTarget.transform : null;
    }

    public void DetectingAttackRange(Transform target)
    {
        var hits = Physics.SphereCastAll(transform.position, attackRange, transform.up, 0);

        if (FindPlayer(hits) != null)
        {
            foundTarget = true;
            applySpeed = 0;
            anim.SetBool("isRun", false);
            if(attackCurtime < 0)
            {
                attackCurtime = attackCooltime;
                tempRoation.transform.LookAt(target);
                targetRotation = Quaternion.Euler(new Vector3(0, tempRoation.transform.eulerAngles.y, 0));
                anim.SetTrigger("isAttack");
            }
        }
        else if(FindPlayer(hits) == null && attackCurtime < 0)
        {
            foundTarget = false;
            applySpeed = 0;
            tempRoation.transform.LookAt(target);
            targetRotation = Quaternion.Euler(new Vector3(0, tempRoation.transform.eulerAngles.y, 0));
        }
        else
        {
            foundTarget = false;
        }
    }

    public void ActivateHitPoint()
    {
        hitPoint.SetActive(true);
    }

    public void DeActivateHitPoint()
    {
        hitPoint.SetActive(false);
    }

    public void ResetSpeed()
    {
        anim.SetInteger("attackType", Random.Range(0, 2));
        anim.ResetTrigger("isAttack");
    }

    public void Walk()
    {
        if (curtime > 0)
        {
            applySpeed = walkSpeed;
            anim.SetBool("isRun", false);
            anim.SetBool("isWalk", true);
        }
        else if (curtime > -3)
        {
            targetRotation = transform.rotation;
            applySpeed = 0;
            anim.SetBool("isRun", false);
            anim.SetBool("isWalk", false);
        }
        else
        {
            curtime = cooltime + Random.Range(0, 3);
            targetRotation = Quaternion.Euler(new Vector3(0, Random.Range(0, 360)));
        }
    }

    public void Run()
    {
        if (!foundTarget && attackCurtime < 0)
        {
            anim.SetBool("isWalk", false);
            anim.SetBool("isRun", true);

            curtime = 0;
            applySpeed = runSpeed;
        }
    }
}
