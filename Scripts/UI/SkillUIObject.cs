using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillUIObject : MonoBehaviour
{
    public Image skillImage;
    public string skillName;
    public TextMeshProUGUI skillNameTxt;
    public string skillType;
    public TextMeshProUGUI skillTypeTxt;
    public Skill skill;

    public void UpdateSkillUI(Sprite _image, string _name, string _type)
    {
        skillImage.sprite = _image;
        skillName = _name;
        skillNameTxt.text = _name;
        skillType = _type;
        skillTypeTxt.text = _type;
    }

    public void OnSkillButtonClicked()
    {
        GetComponentInParent<SkillUI>().SelectingSkill(skill);
        SoundManager.Instance.AudioInEvent("UI_Click");
    }
}
