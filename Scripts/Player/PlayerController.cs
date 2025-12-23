using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public float rollCooltime;
    public float maxStaminaCooltime;
    public float stamina = 1;
    public float targetStamina = 1;

    [HideInInspector] public float baseSpeed;
    [HideInInspector] public float speed;
    public bool isGround;

    float horiz;
    float vert;
    float curtime;

    GameObject model;
    Transform tempRot;
    Rigidbody rigid;
    AnimationController animCon;

    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody>();
        tempRot = transform.Find("TempRot");
        Cursor.lockState = CursorLockMode.Locked;
        model = PlayerInfo.Instance.model;
        animCon = model.GetComponent<AnimationController>();
        stamina = 1;
        targetStamina = 1;
    }

    IEnumerator ActiveReviveButton()
    {
        yield return new WaitForSeconds(4f);
        GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("DeathUI").Find("Revive").gameObject.SetActive(true);
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        if(PlayerInfo.Instance.health <= 0)
        {
            if (!PlayerInfo.Instance.isDeath)
            {
                PlayerInfo.Instance.isDeath = true;
                if (GameManager.Instance.isDungeon) SoundManager.Instance.FadeOutAppliedSound("BGM_Boss_LOOP");
                StartCoroutine(DeathCoroutine());
            }
        }
        else
        {
            PlayerInfo.Instance.isDeath = false;
        }

        if (!PlayerInfo.Instance.isDeath)
        {
            if (PlayerInfo.Instance.questController.isTalking)
            {
                horiz = Mathf.Lerp(horiz, 0, Time.deltaTime * 9);
                vert = Mathf.Lerp(vert, 0, Time.deltaTime * 9);
                animCon.horizontal = horiz;
                animCon.vertical = vert;

                animCon.isRun = false;

                tempRot.LookAt(PlayerInfo.Instance.questController.currentTalkingNPC.transform);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, tempRot.eulerAngles.y, 0), Time.deltaTime * 30);
            }
            else if (PlayerInfo.Instance.isStunned)
            {
                horiz = Mathf.Lerp(horiz, 0, Time.deltaTime * 9);
                vert = Mathf.Lerp(vert, 0, Time.deltaTime * 9);
                animCon.horizontal = horiz;
                animCon.vertical = vert;

                animCon.isRun = false;
            }
            else if (UIManager.Instance.activeEsc || UIManager.Instance.activeSetting)
            {
                horiz = Mathf.Lerp(horiz, 0, Time.deltaTime * 9);
                vert = Mathf.Lerp(vert, 0, Time.deltaTime * 9);
                animCon.horizontal = horiz;
                animCon.vertical = vert;

                animCon.isRun = false;
            }
            else
            {
                Attack();
                Roll();
                Move();
            }
            CheckGround();
            CheckStamina();
        }
        if (!animCon.isRoll) curtime -= Time.deltaTime;
    }

    IEnumerator DeathCoroutine()
    {
        yield return new WaitForSecondsRealtime(1f);
        SoundManager.Instance.AudioInEvent("Player_HeartStop_VFX");
        yield return new WaitForSecondsRealtime(3f);
        SoundManager.Instance.AudioInEvent("BGM_Death");
        GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("DeathUI").gameObject.SetActive(true);
        StartCoroutine(ActiveReviveButton());
    }

    public void CheckGround()
    {
        bool _temp = isGround;
        LayerMask layer = LayerMask.GetMask("Ground");

        isGround = Physics.CheckCapsule(transform.position + Vector3.up * 1.6f, transform.position + Vector3.down * 0.2f, 1.2f, layer);

        if(_temp != isGround)
        {
            _temp = isGround;
            StartCoroutine(FallingStopCoroutine());
        }
    }

    public void CheckStamina()
    {
        if (!PlayerInfo.Instance.canStun && !PlayerInfo.Instance.isStunned)
        {
            targetStamina += Time.deltaTime / maxStaminaCooltime;
            targetStamina = Mathf.Clamp(targetStamina, 0, 1);
            if (targetStamina <= 0)
            {
                StartCoroutine(CheckStunCoroutine());
                PlayerInfo.Instance.canStun = true;
                targetStamina = 0;
            }
        }

        if(PlayerInfo.Instance.staminaFill != null)
        {
            stamina = Mathf.Clamp(Mathf.Lerp(stamina, targetStamina, Time.deltaTime * 10), 0, 1);
            PlayerInfo.Instance.staminaFill.fillAmount = stamina;
        }
    }

    public IEnumerator CheckStunCoroutine()
    {
        yield return new WaitForSeconds(3f);
        PlayerInfo.Instance.canStun = false;
    }

    IEnumerator FallingStopCoroutine()
    {
        PlayerInfo.Instance.canMove = false;
        yield return new WaitForSeconds(0.64f);
        PlayerInfo.Instance.canMove = true;
    }

    public void Attack()
    {
        if (Input.GetKeyDown(KeySetting.keys[KeyAction.ATTACK]) && PlayerInfo.Instance.canAttack)
        {
            if (!PlayerInfo.Instance.isAttack)
            { 
                transform.eulerAngles = new Vector3(0, Camera.main.transform.eulerAngles.y, 0);
                PlayerInfo.Instance.canMove = false;
                PlayerInfo.Instance.canTurn = false;
            }
            PlayerInfo.Instance.isAttack = true;
            animCon.SetTrigger("swordCombo");
            animCon.idle = 1;
        }
    }

    private void Move()
    {
        if (!PlayerInfo.Instance.isAttack)
        {
            int x = 0;
            int y = 0;

            speed = baseSpeed + (float)PlayerInfo.Instance.applySpd / 20;

            if (PlayerInfo.Instance.canMove)
            {
                if (Input.GetKey(KeySetting.keys[KeyAction.FORWARD])) y = 1;
                else if (Input.GetKey(KeySetting.keys[KeyAction.BACKWARD])) y = -1;
                else y = 0;
                if (Input.GetKey(KeySetting.keys[KeyAction.RIGHT])) x = 1;
                else if (Input.GetKey(KeySetting.keys[KeyAction.LEFT])) x = -1;
                else x = 0;

                horiz = animCon.isRoll || !PlayerInfo.Instance.skillController.canMove ? 0 : Mathf.Lerp(horiz, x, Time.deltaTime * 15);
                vert = animCon.isRoll || !PlayerInfo.Instance.skillController.canMove ? 0 : Mathf.Lerp(vert, y, Time.deltaTime * 15);

                PlayerInfo.Instance.isBlock = y < 0;
                Vector3 _move = new Vector3(horiz, 0, vert);

                //if (CheckWall(_move)) return;

                if (Mathf.Abs(horiz) <= 0.0001f) horiz = 0;
                if (Mathf.Abs(vert) <= 0.0001f) vert = 0;
                animCon.horizontal = animCon.isRoll ? 0 : horiz;
                animCon.vertical = animCon.isRoll ? 0 : vert;

                transform.Translate(_move * Time.deltaTime * (PlayerInfo.Instance.isBlock ? speed / 5 : speed));
            }
            else
            {
                animCon.horizontal = 0;
                animCon.vertical = 0;
            }
        }

        if (PlayerInfo.Instance.canTurn)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(new Vector3(0, Camera.main.transform.eulerAngles.y, 0)), Time.deltaTime * 30);
        }
    }

    public bool CheckWall(Vector3 dir)
    {
        float distance = 0.7f;
        Vector3 look = transform.TransformDirection(dir);
        RaycastHit hitInfo;
        Debug.DrawRay(transform.position + Vector3.up, look * distance, Color.red);
        if (Physics.Raycast(transform.position + Vector3.up, look, out hitInfo, distance))
        {
            if (hitInfo.transform.CompareTag("Wall") || hitInfo.transform.CompareTag("NPC") || hitInfo.transform.CompareTag("Enemy") || hitInfo.transform.CompareTag("Boss")) return true;
        }
        return false;
    }

    public void Roll()
    {
        if(Input.GetKeyDown(KeySetting.keys[KeyAction.ROLL]))
        {
            if (stamina >= 0.25f && curtime < 0)
            {
                animCon.SetTrigger("Roll");
                animCon.SetRoll();
                curtime = rollCooltime;
                targetStamina -= 0.25f;
            }
        }
    }
}
