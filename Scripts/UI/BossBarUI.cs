using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossBarUI : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public GameObject bossBarObject;

    [SerializeField] float lerpSpeed;
    public float targetValue;

    Image fillArea;
    Image background;
    TextMeshProUGUI bossName;
    TextMeshProUGUI bossNowHP;
    TextMeshProUGUI bossHPMulti;
    bool foundBoss = false;

    // Start is called before the first frame update
    void Start()
    {
        fillArea = bossBarObject.transform.Find("Fill").GetComponent<Image>();
        background = bossBarObject.transform.Find("Background").GetComponent<Image>();
        bossName = bossBarObject.transform.Find("BossName").GetComponent<TextMeshProUGUI>();
        bossNowHP = bossBarObject.transform.Find("HP Amount").GetComponent<TextMeshProUGUI>();
        bossHPMulti = bossBarObject.transform.Find("HP Multiplier").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        if(GameObject.FindGameObjectWithTag("Boss") != null && !foundBoss)
        {
            foundBoss = true;
            EnemyInfo target = GameObject.FindGameObjectWithTag("Boss").GetComponent<EnemyInfo>();
            UpdateUI(target.name, target.health, target.maxHealth);
        }
        else if(GameObject.FindGameObjectWithTag("Boss") == null)
        {
             bossBarObject.SetActive(false);
        }
        fillArea.fillAmount = Mathf.Lerp(fillArea.fillAmount, targetValue, Time.deltaTime * lerpSpeed);
    }

    public void UpdateUI(string name, float nowHP, float maxHP)
    {
        bossBarObject.SetActive(true);
        bossName.text = name;
        int m = Mathf.FloorToInt(nowHP / 100);
        targetValue = (nowHP - (m * 100)) / 100;
        SetBackgroundColor(m);
        bossNowHP.text = Mathf.RoundToInt(nowHP) + " / " + maxHP;
        bossHPMulti.text = (m != 0) ? "¡¿ " + (m + 1) : "";
    }

    void SetBackgroundColor(int n)
    {
        float n_f = 0;
        float n_b = 0;
        if (n >= 6)
        {
            for (int i = 0; i < n % 6; i++) n_f += 25f + i * 15.75f;
            for (int i = 0; i < n % 6-1; i++) n_b += 25f + i * 15.75f;
            fillArea.color = Color.HSVToRGB(n_f / 360f, 0.75f, 0.75f);
            if (n_f == 0) n_b = 282f;
            background.color = Color.HSVToRGB(n_b / 360f, 0.75f, 0.75f);
        }
        else
        {
            for (int i = 0; i < n; i++) n_f += 25f + i * 15.75f;
            for (int i = 0; i < n-1; i++) n_b += 25f + i * 15.75f;
            
            fillArea.color = Color.HSVToRGB(n_f / 360f, 0.75f, 0.75f);
            if(n == 0) background.color = Color.HSVToRGB(0, 0, 0.15f);
            else background.color = Color.HSVToRGB(n_b / 360f, 0.75f, 0.75f);
        }
    }
}
