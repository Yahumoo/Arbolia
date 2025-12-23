using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingManager : Singleton<SettingManager>, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public GameObject escUI;
    public GameObject settingUI;
    public GameObject blockUI;

    // Update is called once per frame
    public void OnUpdate()
    {
        if(GameObject.FindGameObjectWithTag("MainCanvas") != null && escUI == null)
        {
            escUI = GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("EscUI").gameObject;
            settingUI = GameObject.FindGameObjectWithTag("MainCanvas").transform.Find("SettingUI").gameObject;
            blockUI = settingUI.transform.Find("BlockObj").gameObject;

            escUI.SetActive(false);
            settingUI.SetActive(false);
            blockUI.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Escape) && GameManager.Instance.isGameStart)
        {
            EscControl();
        }
    }

    public void SettingControl()
    {
        if (UIManager.Instance.activeEsc)
        {
            UIManager.Instance.activeSetting = !UIManager.Instance.activeSetting;
            settingUI.SetActive(UIManager.Instance.activeSetting);
            blockUI.SetActive(false);

            InputManager.Instance.controlContent.transform.parent.parent.gameObject.SetActive(true);
            InputManager.Instance.graphicContent.transform.parent.parent.gameObject.SetActive(false);
            InputManager.Instance.soundContent.transform.parent.parent.gameObject.SetActive(false);
        }
    }

    public void EscControl()
    {
        if (!UIManager.Instance.activeSetting)
        {
            UIManager.Instance.activeEsc = !UIManager.Instance.activeEsc;

            escUI.SetActive(UIManager.Instance.activeEsc);
            settingUI.SetActive(false);
            blockUI.SetActive(false);
        }
    }
}
