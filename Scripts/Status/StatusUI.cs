using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusUI : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public GameObject statusPanel;

    public TextMeshProUGUI playerNameField;

    public TextMeshProUGUI levelField;
    public TextMeshProUGUI expField;
    public Slider expBar;

    public TextMeshProUGUI pointField;

    public TextMeshProUGUI hpField;
    public TextMeshProUGUI atkField;
    public TextMeshProUGUI defField;
    public TextMeshProUGUI spdField;

    public TextMeshProUGUI healthField;
    public Image healthBar;

    private void Start()
    {
        
    }

    public void OnUpdate()
    {
        if (!(UIManager.Instance.activeEsc || UIManager.Instance.activeSetting))
        {
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.STATUS_UI]))
            {
                if (!PlayerInfo.Instance.questController.isTalking) ActiveStatusUI();
            }
            if (PlayerInfo.Instance.questController.isTalking)
            {
                UIManager.Instance.activeStatus = false;
                statusPanel.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                PlayerInfo.Instance.freeLookCam.m_XAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity;
                PlayerInfo.Instance.freeLookCam.m_YAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity / 150f;
                PlayerInfo.Instance.canAttack = false;
                UpdateUI();
            }
        } 
    }

    public void ActiveStatusUI()
    {
        UIManager.Instance.activeStatus = !UIManager.Instance.activeStatus;
        statusPanel.SetActive(UIManager.Instance.activeStatus);
        PlayerInfo.Instance.statusController.UpdateStatus();
        UpdateUI();
    }

    public void OnClickPlusButton(string type)
    {
        if(PlayerInfo.Instance.statusController.point > 0)
        {
            PlayerInfo.Instance.statusController.point--;
            switch (type)
            {
                case "HP":
                    PlayerInfo.Instance.maxHealth++;
                    break;
                case "ATK":
                    PlayerInfo.Instance.initDamage++;
                    break;
                case "DEF":
                    PlayerInfo.Instance.defAmount++;
                    break;
                case "SPD":
                    PlayerInfo.Instance.spdAmount++;
                    break;
                default:
                    Debug.LogError("Please Check the button.");
                    break;
            }
            PlayerInfo.Instance.statusController.UpdateStatus();
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        playerNameField.text = PlayerInfo.Instance.nickname;
        levelField.text = "Lv: " + PlayerInfo.Instance.statusController.level;
        expField.text = PlayerInfo.Instance.statusController.exp + " / " + PlayerInfo.Instance.statusController.maxExp;
        expBar.value = PlayerInfo.Instance.statusController.exp == 0 ? 0 : (PlayerInfo.Instance.statusController.exp / PlayerInfo.Instance.statusController.maxExp);
        pointField.text = "Point: " + PlayerInfo.Instance.statusController.point;
        hpField.text = "HP " + PlayerInfo.Instance.applyHealth;
        atkField.text = "ATK " + PlayerInfo.Instance.applyAtk;
        defField.text = "DEF " + PlayerInfo.Instance.applyDef;
        spdField.text = "SPD " + PlayerInfo.Instance.applySpd;
        healthField.text = PlayerInfo.Instance.health + " / " + PlayerInfo.Instance.applyHealth;
        healthBar.fillAmount = PlayerInfo.Instance.health / PlayerInfo.Instance.applyHealth;
        PlayerInfo.Instance.UpdateHealthBar();
    }
}
