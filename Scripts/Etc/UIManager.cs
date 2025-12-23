using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text.RegularExpressions;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : Singleton<UIManager>, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public bool activeStatus = false;
    public bool activeInventory = false;
    public bool activeSkillList = false;
    public bool activeQuest = false;
    public bool activeCreate = false;
    public bool activeInteraction = false;
    public bool activeEsc = false;
    public bool activeSetting = false;

    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(scene.name != "LoadScene")
            if(GameManager.Instance.isLoadComplete)
                StartCoroutine(AfterSceneLoad());
    }

    public IEnumerator AfterSceneLoad() //데이터 로드
    {
        yield return new WaitForSeconds(0.25f);
        DataManager.Instance.LoadAllData();
        PlayerInfo.Instance.isDeath = false;
        yield return new WaitForSeconds(0.25f);

        AfterSceneLoadLoading();
        yield return new WaitForSeconds(0.25f);

        StartCoroutine(FadeIn());
        yield return new WaitForSeconds(0.5f);

        StartCoroutine(TitleCoroutine());
    }

    public void AfterSceneLoadLoading()
    {
        InventoryUI.Instance.GetComponent<SkillUI>().SkillImageSet();

        for (int i = 0; i < InputManager.Instance.keyButtons.Length; i++)
        {
            string keyName = Regex.Replace(KeySetting.keys[(KeyAction)i].ToString(), "(\\B[A-Z])", " $1");
            InputManager.Instance.keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = keyName;
        }

        PlayerInfo.Instance.freeLookCam.m_XAxis.Value = 0;
        PlayerInfo.Instance.freeLookCam.m_YAxis.Value = 0.5f;
        PlayerInfo.Instance.statusController.UpdateStatus();
        PlayerInfo.Instance.transform.position = GameObject.FindGameObjectWithTag("Spawn").transform.position + Vector3.up * 1f;
        PlayerInfo.Instance.transform.rotation = Quaternion.Euler(0, 180 + GameObject.FindGameObjectWithTag("Spawn").transform.eulerAngles.y, 0);

        if (SceneManager.GetActiveScene().name.Contains("Dungeon"))
            SoundManager.Instance.FadeInAppliedSound("BGM_Boss_LOOP");
        else
            SoundManager.Instance.sounds["BGM_Boss_LOOP"].volume = 0;

        PlayerInfo.Instance.statusController.UpdateStatus();
        PlayerInfo.Instance.UpdateHealthBar();
        GameManager.Instance.InitializeCanvas();
        PlayerInfo.Instance.inventoryController.onChangeItem.Invoke();
        PlayerInfo.Instance.minimapController.ReloadMinimap();

        PlayerInfo.Instance.GetComponent<Rigidbody>().isKinematic = false;
    }

    IEnumerator TitleCoroutine()
    {
        GameObject titlePanel = InventoryUI.Instance.transform.GetChild(0).GetChild(0).gameObject;
        titlePanel.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 80);
        titlePanel.GetComponentInChildren<TextMeshProUGUI>().text = " < 제 " + GameManager.Instance.floor + "계층 " + (GameManager.Instance.isDungeon ? "던전 " : "") + "> ";
        yield return new WaitForSeconds(0.5f);

        float time = 0;
        while (time < 1f)
        {
            float finalTime = time / 1f;
            titlePanel.GetComponent<RectTransform>().sizeDelta = Vector2.Lerp(titlePanel.GetComponent<RectTransform>().sizeDelta, new Vector2(2000, 80), finalTime);
            time += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(3f);

        float _time = 0;
        while (_time < 1f)
        {
            float finalTime = _time / 1f;
            titlePanel.GetComponent<RectTransform>().sizeDelta = Vector2.Lerp(titlePanel.GetComponent<RectTransform>().sizeDelta, new Vector2(0, 80), finalTime);
            _time += Time.deltaTime;
            yield return null;
        }
        titlePanel.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 80);
    }

    public IEnumerator FadeIn()
    {
        Image blackScreenImage = InventoryUI.Instance.transform.Find("BlackScreen").GetComponent<Image>();
        blackScreenImage.color = new Color(0, 0, 0, 1);
        blackScreenImage.gameObject.SetActive(true);

        for (float i = 0; i < 0.5f; i += 0.01f)
        {
            blackScreenImage.color = new Color(0, 0, 0, blackScreenImage.color.a - 0.01f / 0.5f);
            yield return new WaitForSeconds(0.01f);
        }

        blackScreenImage.color = new Color(0, 0, 0, 1);
        blackScreenImage.gameObject.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        if(GameObject.FindGameObjectWithTag("Player") != null)
        {
            if (activeStatus || activeInventory || activeSkillList || activeQuest || activeCreate || activeEsc || activeSetting || activeInteraction || PlayerInfo.Instance.isDeath || PlayerInfo.Instance.questController.isTalking)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                PlayerInfo.Instance.canAttack = false;
                PlayerInfo.Instance.freeLookCam.m_XAxis.m_MaxSpeed = 0;
                PlayerInfo.Instance.freeLookCam.m_YAxis.m_MaxSpeed = 0;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                PlayerInfo.Instance.canAttack = true;
                PlayerInfo.Instance.freeLookCam.m_XAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity;
                PlayerInfo.Instance.freeLookCam.m_YAxis.m_MaxSpeed = PlayerInfo.Instance.sensitivity / 150f;
            }
        }
    }

    private void Update()
    {
        if (!GameManager.Instance.isGameStart)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            PlayerInfo.Instance.canAttack = false;
            PlayerInfo.Instance.freeLookCam.m_XAxis.m_MaxSpeed = 0;
            PlayerInfo.Instance.freeLookCam.m_YAxis.m_MaxSpeed = 0;
        }
    }
}
