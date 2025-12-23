using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerInfo : Singleton<PlayerInfo>, IUpdatable
{
    public string nickname; //
    public float sensitivity; //
    
    public float maxHealth; //
    public float defAmount; //
    public float initDamage; //
    public float spdAmount; //
    public float criticalProb; //
    public float criticalPercent; //

    public float damagePercent = 1f; //
    public float invincTime; //

    public float health; //
    [HideInInspector] public float applyHealth;
    [HideInInspector] public float applyDef;
    [HideInInspector] public float applyAtk;
    [HideInInspector] public float applySpd;
    [HideInInspector] public float applyCriticalProb;
    [HideInInspector] public float applyCriticalPercent;

    public bool isDeath; //
    [HideInInspector] public bool canMove;
    [HideInInspector] public bool canTurn;
    [HideInInspector] public bool canAttack;
    [HideInInspector] public bool isAttack;
    [HideInInspector] public bool isBlock;
    [HideInInspector] public bool isInvinc = false;
    public bool canStun;
    public bool isStunned;

    [HideInInspector] public AnimationController animationController;
    [HideInInspector] public PlayerController playerController;
    [HideInInspector] public InventoryController inventoryController;
    [HideInInspector] public QuestController questController;
    [HideInInspector] public StatusController statusController;
    [HideInInspector] public SkillController skillController;
    [HideInInspector] public InteractionController interactionController;
    [HideInInspector] public MinimapController minimapController;
    [HideInInspector] public EquipmentController equipmentController;
    
    public GameObject canvas;
    public GameObject hitPoint;  //
    public GameObject giveDamageEffect; //
    public GameObject giveDamageCriticalEffect; //
    public GameObject slashHitEffect; //
    public GameObject slashHitCriticalEffect; //
    public GameObject hitEffect; //
    public CinemachineFreeLook freeLookCam;
    public GameObject model; //
    public Image fillBar;
    public TMPro.TextMeshProUGUI hpText;
    public Image vignette;
    public Image staminaFill;

    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
        animationController = GetComponent<AnimationController>();
        playerController = GetComponent<PlayerController>();
        inventoryController = GetComponent<InventoryController>();
        questController = GetComponent<QuestController>();
        statusController = GetComponent<StatusController>();
        skillController = GetComponent<SkillController>();
        interactionController = GetComponent<InteractionController>();
        minimapController = GetComponent<MinimapController>();
        equipmentController = GetComponent<EquipmentController>();

        freeLookCam = GetComponentInChildren<CinemachineFreeLook>();

        freeLookCam.m_XAxis.Value = 180;
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
    }

    public void UpdateHealthBar()
    {
        hpText.text = health + " / " + applyHealth;
        StartCoroutine(HealthBarCoroutine());
        StartCoroutine(VignetteCoroutine());
    }

    IEnumerator HealthBarCoroutine()
    {
        float time = 0.5f;
        while(time / 0.5f > 0)
        {
            float finalTime = time / 0.5f;
            fillBar.fillAmount = Mathf.Lerp(fillBar.fillAmount, health / applyHealth, finalTime);
            time -= Time.deltaTime;
            yield return null;
        }
        fillBar.fillAmount = health / applyHealth;
    }

    IEnumerator VignetteCoroutine()
    {
        if(health / applyHealth < 0.25f)
        {
            while (vignette.color.a < 0.5f)
            {
                vignette.color += new Color(0, 0, 0, 0.01f);
                yield return null;
            }
            vignette.color = new Color(vignette.color.r, vignette.color.g, vignette.color.b, 0.5f);
        }
        else
        {
            while (vignette.color.a > 0)
            {
                vignette.color -= new Color(0, 0, 0, 0.01f);
                yield return null;
            }
            vignette.color = new Color(vignette.color.r, vignette.color.g, vignette.color.b, 0);
        }
        
    }

    public void UseHpPotion(float healingPoint, bool isInstant)
    {
        if (isInstant) health = Mathf.RoundToInt(Mathf.Clamp(health + (applyHealth * healingPoint / 100), 0, applyHealth));
        else StartCoroutine(DurationHeal(healingPoint));
        UpdateHealthBar();
        statusController.statusUI.UpdateUI();
    }

    public IEnumerator Invincibility()
    {
        isInvinc = true;
        yield return new WaitForSeconds(invincTime);
        isInvinc = false;
    }

    IEnumerator DurationHeal(float healingPoint)
    {
        for (int i = 0; i < 50; i++)
        {
            health = Mathf.RoundToInt(Mathf.Clamp(health + (healingPoint / 50), 0, applyHealth));
            UpdateHealthBar();
            statusController.statusUI.UpdateUI();
            yield return new WaitForSeconds(0.1f);
        }
    }

    public bool ProbCalc(int seed, float targetProb)
    {
        Random.InitState(seed);

        float r = Random.Range(0, 100);
        if (r >= 100 - targetProb)
        {
            return true;
        }

        return false;
    }

    public void GiveDamage(EnemyInfo mob, float amount, bool isCritical)
    {
        float final = amount * damagePercent;

        if (mob.health - final > 0)
        {
            mob.health -= final;
            if(mob.type != KillTarget.Boss && mob.type != KillTarget.None)
            {
                mob.GetComponent<Rigidbody>().velocity = transform.forward * 6;
                mob.GetComponent<EnemyController>().anim.SetTrigger("isHit");
            }

            GameObject eff = Instantiate(isCritical ? giveDamageCriticalEffect : giveDamageEffect,
                        Vector3.zero, mob.GetComponentInChildren<Canvas>().transform.rotation, mob.GetComponentInChildren<Canvas>().transform);
            eff.GetComponent<RectTransform>().localPosition = new Vector3(Random.Range(-20f, 20f), Random.Range(0f, 15f), Random.Range(-3f, 3f));
            eff.GetComponentInChildren<TextMeshProUGUI>().text = Mathf.RoundToInt(final).ToString();
            
            Destroy(eff, 1);
        }
        else 
        {
            if(mob.state == EnemyState.Alive)
            {
                mob.state = EnemyState.Dead;
                foreach (Quest _quest in questController.acceptedQuest)
                {
                    if (_quest.killTarget == mob.type)
                    {
                        _quest.killAmount++;
                    }
                }
                mob.health = 0;
                statusController.GiveExp(mob.exp);
            }
        }
        if(mob.type != KillTarget.Boss) mob.GetComponentInChildren<SubCanvas>().UpdateHealthBar(mob.health, mob.maxHealth);
        else canvas.GetComponent<BossBarUI>().UpdateUI(mob.name, mob.health, mob.maxHealth);
        questController.CheckingQuestCompletion();
    }

    public void OnUpdate()
    {
        if(GameObject.FindGameObjectWithTag("MainCanvas") != null && canvas == null)
        {
            canvas = GameObject.FindGameObjectWithTag("MainCanvas");
            fillBar = canvas.transform.Find("BaseUI").Find("HealthBar").Find("Fill").GetComponent<Image>();
            hpText = canvas.transform.Find("BaseUI").Find("HealthBar").Find("HPText").GetComponent<TMPro.TextMeshProUGUI>();
            vignette = canvas.transform.Find("Vignette").GetComponent<Image>();
            staminaFill = canvas.transform.Find("BaseUI").Find("Stamina").Find("Fill").GetComponent<Image>();
            UpdateHealthBar();
        }
    }
}
