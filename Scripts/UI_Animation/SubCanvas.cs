using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SubCanvas : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public Image healthBar;

    private void Start()
    {
        
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        transform.rotation = Quaternion.LookRotation(transform.position - PlayerInfo.Instance.freeLookCam.transform.position);
    }

    public void UpdateHealthBar(float hp, float maxHp)
    {
        healthBar.fillAmount = hp / maxHp;
    }
}
