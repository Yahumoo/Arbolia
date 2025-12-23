using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ProjectileSkill : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public float damage;
    public float speed;
    public bool explode;
    public GameObject explodeObj;
    Rigidbody rigid;

    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody>();
        Destroy(gameObject, 20);
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        rigid.velocity = transform.forward * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other != null)
        {
            if (other.transform.GetComponent<EnemyInfo>() != null)
            {
                EnemyInfo mob = other.GetComponent<EnemyInfo>();

                if (mob.state == EnemyState.Dead) return;

                float finalDamage;
                bool isCritical = false;
                float seed = DateTime.Now.Millisecond + (PlayerInfo.Instance.statusController.maxExp) * Mathf.RoundToInt(UnityEngine.Random.Range(1, 100));
                if (PlayerInfo.Instance.ProbCalc((int)seed, PlayerInfo.Instance.applyCriticalProb))
                {
                    isCritical = true;
                    finalDamage = (PlayerInfo.Instance.applyAtk + damage) * PlayerInfo.Instance.applyCriticalPercent / 100;
                }
                else finalDamage = (PlayerInfo.Instance.applyAtk + damage);

                if (mob.type != KillTarget.Boss)
                    mob.GetComponent<EnemyController>().GotDamage();

                PlayerInfo.Instance.GiveDamage(mob, finalDamage, isCritical);
                if (explode)
                {
                    Destroy(this.gameObject);
                    GameObject explodeEff = Instantiate(explodeObj, transform.position, transform.rotation, null);
                    Destroy(explodeEff, 5);
                }
            }
        }
        PlayerInfo.Instance.statusController.statusUI.UpdateUI();
    }
}
