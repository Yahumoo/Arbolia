using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    [HideInInspector] public float horizontal;
    [HideInInspector] public float vertical;
    [HideInInspector] public float rollHoriz;
    [HideInInspector] public float rollVert;
    [HideInInspector] public bool isRun;
    [HideInInspector] public bool isRoll;
    [HideInInspector] public float idle = 1;
    [HideInInspector] public bool isDeath;
    [HideInInspector] public bool isGround;
    [HideInInspector] public bool isBlocking;
    [HideInInspector] public bool isStunned;

    bool isLowHP = false;
    bool enemyDetected = false;

    Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        bool a = enemyDetected;
        bool b = isLowHP;

        int x;
        int y;

        if (Input.GetKey(KeySetting.keys[KeyAction.FORWARD])) y = 1;
        else if (Input.GetKey(KeySetting.keys[KeyAction.BACKWARD])) y = -1;
        else y = 0;
        if (Input.GetKey(KeySetting.keys[KeyAction.RIGHT])) x = 1;
        else if (Input.GetKey(KeySetting.keys[KeyAction.LEFT])) x = -1;
        else x = 0;

        rollHoriz = isRoll ? rollHoriz : x;
        rollVert = isRoll ? rollVert : y;
        if (!isRoll) isRun = !(x == 0 && y == 0);
        else isRun = false;

        isGround = PlayerInfo.Instance.playerController.isGround;
        isDeath = PlayerInfo.Instance.isDeath;
        isBlocking = PlayerInfo.Instance.isBlock;
        isStunned = PlayerInfo.Instance.isStunned;

        anim.SetBool("isRun", isRun);
        anim.SetFloat("horizontal", horizontal);
        anim.SetFloat("vertical", vertical);
        anim.SetFloat("idle", idle);
        anim.SetFloat("rollHoriz", rollHoriz);
        anim.SetFloat("rollVert", rollVert);
        anim.SetBool("isDeath", isDeath);
        anim.SetBool("isGround", isGround);
        anim.SetBool("isBlocking", isBlocking);
        anim.SetBool("isStunned", isStunned);

        CheckEnemy();
        if (PlayerInfo.Instance.health / PlayerInfo.Instance.applyHealth < 0.25f) isLowHP = true;
        else isLowHP = false;

        if (!isDeath)
        {
            if (a != enemyDetected) SoundManager.Instance.sounds["BGM_Battle_LOOP"].Play();
            if (b != isLowHP) { SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].Play(); SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].Play(); }
            
            if (enemyDetected)
            {
                if (SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume > 0.999f)
                {
                    SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume = 1;
                }
                else
                {
                    SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume = Mathf.Lerp(SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume, 1, Time.deltaTime * 3);
                }
            }
            else
            {
                if (SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume < 0.001f)
                {
                    SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume = 0;
                }
                else
                {
                    SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume = Mathf.Lerp(SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume, 0, Time.deltaTime * 3);
                }
            }

            if (isLowHP)
            {
                if (SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume > 0.999f)
                {
                    SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume = 1;
                    SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume = 1;
                }
                else
                {
                    SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume = Mathf.Lerp(SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume, 1, Time.deltaTime * 10);
                    SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume = Mathf.Lerp(SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume, 1, Time.deltaTime * 10);
                }
            }
            else
            {
                if (SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume < 0.001f)
                {
                    SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume = 0;
                    SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume = 0;
                }
                else
                {
                    SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume = Mathf.Lerp(SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume, 0, Time.deltaTime * 10);
                    SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume = Mathf.Lerp(SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume, 0, Time.deltaTime * 10);
                }
            }
        }
        else
        {
            SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume = Mathf.Lerp(SoundManager.Instance.sounds["BGM_Battle_LOOP"].volume, 0, Time.deltaTime * 10);
            SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume = Mathf.Lerp(SoundManager.Instance.sounds["Player_LowHP_LOOP_VOICE"].volume, 0, Time.deltaTime * 10);
            SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume = Mathf.Lerp(SoundManager.Instance.sounds["Player_LowHP_Heartbeat_LOOP_VFX"].volume, 0, Time.deltaTime * 10);
        }
    }

    public void CheckEnemy()
    {
        bool isEnemyExist = false;

        RaycastHit[] hitInfo = Physics.SphereCastAll(transform.position, 20, Vector3.up, 0);
        foreach(var hit in hitInfo)
        {
            if (hit.transform.CompareTag("Enemy"))
            {
                isEnemyExist = true;
                break;
            }
        }
        enemyDetected = isEnemyExist;
    }

    public void ActivateHitPoint()
    {
        PlayerInfo.Instance.hitPoint.SetActive(true);
    }

    public void DeactivateHitPoint()
    {
        PlayerInfo.Instance.hitPoint.SetActive(false);
    }

    public void AttackStart()
    {
        PlayerInfo.Instance.canMove = false;
        PlayerInfo.Instance.canTurn = false;
    }

    public void ResetCanMove()
    {
        PlayerInfo.Instance.canMove = true;
        PlayerInfo.Instance.isAttack = false;
        ResetTrigger("swordCombo");
    }

    public void SetCanTurn()
    {
        PlayerInfo.Instance.canTurn = true;
        //PlayerInfo.Instance.isAttack = false;
        ResetTrigger("swordCombo");
    }

    public void SetIdle()
    {
        PlayerInfo.Instance.canTurn = false;
        PlayerInfo.Instance.canMove = true;
        ResetTrigger("swordCombo");
    }

    public void SetRoll()
    {
        isRoll = true;
        PlayerInfo.Instance.canMove = false;
        PlayerInfo.Instance.canTurn = false;
        PlayerInfo.Instance.canAttack = false;
        PlayerInfo.Instance.isAttack = false;
        DeactivateHitPoint();
    }

    public void ResetRoll()
    {
        PlayerInfo.Instance.canMove = true;
        PlayerInfo.Instance.canTurn = false;
        PlayerInfo.Instance.canAttack = true;
        isRoll = false;
    }

    public void SetStun()
    {
        PlayerInfo.Instance.isBlock = false;
    }

    public void ResetStun()
    {
        PlayerInfo.Instance.isBlock = false;
        PlayerInfo.Instance.isStunned = false;
        PlayerInfo.Instance.canStun = false;
        PlayerInfo.Instance.canMove = true;
        PlayerInfo.Instance.canTurn = true;
        PlayerInfo.Instance.canAttack = false;
    }

    public void SetRun()
    {
        idle = 1;
        PlayerInfo.Instance.canTurn = true;
    }

    public void AddIdleCount()
    {
        idle++;
    }

    public void ResetIdleCount()
    {
        idle = 1;
    }

    public void AudioInEvent(string n)
    {
        SoundManager.Instance.AudioInEvent(n);
    }

    public void SetFloat(string name, float amount)
    {
        anim.SetFloat(name, amount);
    }

    public void SetTrigger(string name)
    {
        anim.SetTrigger(name);
    }

    public void SetInteger(string name, int amount)
    {
        anim.SetInteger(name, amount);
    }

    public void SetBool(string name, bool value)
    {
        anim.SetBool(name, value);
    }

    public void ResetTrigger(string name)
    {
        anim.ResetTrigger(name);
    }
}
