using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusController : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public int level; //
    public float exp; //
    public float maxExp; //
    public float maxExpIncrese; //

    public int point; //

    public GameObject levelUpEff;
    public Canvas canvas;
    public StatusUI statusUI;

    public void GiveExp(int amount)
    {
        exp += amount;
        LevelCheck();
    }

    public void LevelCheck()
    {
        bool isLevelUp = false;
        while (exp >= maxExp)
        {
            isLevelUp = true;
            levelUpEff.SetActive(true);
            exp = Mathf.Abs(maxExp - exp);
            maxExp = Mathf.RoundToInt(maxExp + maxExpIncrese + maxExpIncrese * Mathf.RoundToInt(level / 15));
            level++;
            point++;
            PlayerInfo.Instance.maxHealth++;
            PlayerInfo.Instance.initDamage++;
            PlayerInfo.Instance.defAmount++;
            PlayerInfo.Instance.spdAmount++;
            PlayerInfo.Instance.health = PlayerInfo.Instance.applyHealth;
            UpdateStatus();
            statusUI.UpdateUI();
        }
        if(isLevelUp) SoundManager.Instance.AudioInEvent("Player_LevelUp_VFX");
    }

    public void OnUpdate()
    {
        if(GameObject.FindGameObjectWithTag("MainCanvas") != null && canvas == null)
        {
            canvas = GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<Canvas>();
            statusUI = canvas.GetComponent<StatusUI>();
        }
    }

    public void UpdateStatus()
    {
        PlayerInfo p = PlayerInfo.Instance;
        p.applyHealth = p.maxHealth + p.equipmentController.hpAddition;
        p.applyDef = p.defAmount + p.equipmentController.defAddition;
        p.applyAtk = p.initDamage + p.equipmentController.atkAddition;
        p.applySpd = p.spdAmount + p.equipmentController.spdAddition;
        p.applyCriticalProb = p.criticalProb + p.equipmentController.critProbAddition;
        p.applyCriticalPercent = p.criticalPercent + p.equipmentController.critPercentAddition;
    }
}
