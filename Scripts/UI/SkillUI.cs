using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;
using TMPro;

public class SkillUI : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public GameObject skillListPanel;
    public GameObject skillUIObject;

    public Skill[] skills;
    public Transform skillListHolder;

    public Button[] slotBtns;
    public Image[] skillImages;
    public Transform slotHolder;
    public Image[] skillCooltimeImages;
    public TextMeshProUGUI[] skillCooltimeTexts;
    public Skill selectedSkill;
    public GameObject selectDisableObj;
    public Image selectDisableObjImage;

    string InvertSkillType(int k)
    {
        string result = "";
        switch (k)
        {
            case 0:
                result = "마법";
                break;
            case 1:
                result = "일반";
                break;
            case 2:
                result = "버프";
                break;
            case 3:
                result = "카운터";
                break;
        }
        return result;
    }

    Color SetColorBySkillType(int k)
    {
        Color result = Color.white;
        switch (k)
        {
            case 0:
                result = new Color(0.638876f, 0, 1);
                break;
            case 1:
                result = new Color(1, 1, 1);
                break;
            case 2:
                result = new Color(0, 1, 0);
                break;
            case 3:
                result = new Color(0, 0.6976147f, 1);
                break;
        }
        return result;
    }

    private void Start()
    {
        skills = PlayerInfo.Instance.GetComponentsInChildren<Skill>();
        foreach (Skill _skill in skills)
        {
            GameObject _obj = Instantiate(skillUIObject, skillListHolder);
            _obj.GetComponentInChildren<SkillUIObject>().UpdateSkillUI(_skill.skillImage, _skill.skillName, InvertSkillType(_skill.skillType));
            _obj.GetComponentInChildren<SkillUIObject>().skillTypeTxt.color = SetColorBySkillType(_skill.skillType);
            _obj.GetComponentInChildren<SkillUIObject>().skill = _skill;
        }
    }

    public void OnUpdate()
    {
        if (!(UIManager.Instance.activeEsc || UIManager.Instance.activeSetting))
        {
            if (Input.GetKeyDown(KeySetting.keys[KeyAction.SKILL_UI]))
            {
                if (!PlayerInfo.Instance.questController.isTalking) SkillListControl();
            }
            if (PlayerInfo.Instance.questController.isTalking)
            {
                UIManager.Instance.activeSkillList = false;
                skillListPanel.SetActive(false);
                Cursor.lockState = CursorLockMode.None;
                PlayerInfo.Instance.freeLookCam.m_XAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity;
                PlayerInfo.Instance.freeLookCam.m_YAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity / 150f;
                PlayerInfo.Instance.canAttack = false;
            }
        }
    }
    public void SkillImageSet()
    {
        for(int i = 0; i< PlayerInfo.Instance.skillController.skills.Count; i++)
        {
            if(PlayerInfo.Instance.skillController.skills[i] != null)
            {
                skillImages[i].sprite = PlayerInfo.Instance.skillController.skills[i].skillImage;
                skillImages[i].gameObject.SetActive(true);
            }
        }
    }


    public void CooldownStart(int index)
    {
        skillCooltimeImages[index].gameObject.SetActive(true);
        skillCooltimeTexts[index].gameObject.SetActive(true);
        StartCoroutine(ImageCooldownCoroutine(index));
    }

    IEnumerator ImageCooldownCoroutine(int index)
    {
        float time = 0f;
        Skill nowSkill = PlayerInfo.Instance.skillController.skills[index];
        while(nowSkill.curtime / nowSkill.cooltime > 0)
        {
            float finalTime = time / nowSkill.cooltime;
            skillCooltimeImages[index].fillAmount = Mathf.Lerp(skillCooltimeImages[index].fillAmount, nowSkill.curtime / nowSkill.cooltime, finalTime);
            skillCooltimeTexts[index].text = nowSkill.curtime.ToString("F1");
            time += Time.deltaTime;
            yield return null;
        }
        skillCooltimeImages[index].gameObject.SetActive(false);
        skillCooltimeTexts[index].gameObject.SetActive(false);
        skillCooltimeImages[index].fillAmount = 1;
    }

    public void SkillListControl()
    {
        selectedSkill = null;
        UIManager.Instance.activeSkillList = !UIManager.Instance.activeSkillList;
        skillListPanel.SetActive(UIManager.Instance.activeSkillList);
    }

    public void SelectingSkill(Skill _skill)
    {
        selectedSkill = _skill;
        selectDisableObj.SetActive(true);
        selectDisableObjImage.sprite = _skill.skillImage;
        foreach(Button _btn in slotBtns)
        {
            _btn.gameObject.SetActive(true);
        }
    }
    
    public void OnCheckButtonClicked(int index)
    {
        if(PlayerInfo.Instance.skillController.skills[index] != null)
        {
            int prevSlot = 0;
            Skill prevSkill;

            foreach (Skill _skill in PlayerInfo.Instance.skillController.skills)
            {
                if (selectedSkill.skillName == _skill.skillName) break;
                prevSlot++;
            }
            prevSkill = PlayerInfo.Instance.skillController.skills[index];
            skillImages[prevSlot].sprite = prevSkill.skillImage;
            PlayerInfo.Instance.skillController.skills[prevSlot] = prevSkill;
            skillImages[prevSlot].gameObject.SetActive(true);

            skillImages[index].sprite = selectedSkill.skillImage;
            PlayerInfo.Instance.skillController.skills[index] = selectedSkill;
            skillImages[index].gameObject.SetActive(true);
        }
        else
        {
            skillImages[index].sprite = selectedSkill.skillImage;
            PlayerInfo.Instance.skillController.skills[index] = selectedSkill;
            skillImages[index].gameObject.SetActive(true);
        }

        selectedSkill = null;
        selectDisableObj.SetActive(false);
        for(int i = 0; i< slotBtns.Length; i++)
        {
            slotBtns[i].gameObject.SetActive(false);
        }
    }

    public void CancelSelecting()
    {
        selectedSkill = null;
        selectDisableObj.SetActive(false);
        foreach (Button _btn in slotBtns)
        {
            _btn.gameObject.SetActive(false);
        }
    }
}
