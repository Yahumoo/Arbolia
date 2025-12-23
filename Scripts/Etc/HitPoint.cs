using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class HitPoint : MonoBehaviour
{
    public bool isCounterAttack = false;
    public float weaponDamage;
    EnemyInfo thisMob;
    PlayerInfo player;

    // Start is called before the first frame update
    void Start()
    {
        if(GetComponentInParent<PlayerInfo>() != null) player = GetComponentInParent<PlayerInfo>();
        else thisMob = GetComponentInParent<EnemyInfo>();

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other != null)
        {
            if(other.GetComponent<EnemyInfo>() != null) //몹 피격
            {
                if(player != null)
                {
                    EnemyInfo mob = other.GetComponent<EnemyInfo>();

                    if (mob.state == EnemyState.Dead) return;

                    if (isCounterAttack && mob.canCounter)
                    {
                        mob.StartCoroutine(mob.CounterSuccessCoroutine());
                        SoundManager.Instance.sounds["Player_Countered_VFX"].Play();
                    }

                    float finalDamage;
                    bool isCritical = false;
                    float seed = DateTime.Now.Millisecond + (PlayerInfo.Instance.statusController.maxExp) * Mathf.RoundToInt(UnityEngine.Random.Range(1, 100));
                    if (PlayerInfo.Instance.ProbCalc((int)seed, PlayerInfo.Instance.applyCriticalProb))
                    {
                        isCritical = true;
                        finalDamage = (PlayerInfo.Instance.applyAtk + weaponDamage) * PlayerInfo.Instance.applyCriticalPercent / 100;
                    }
                    else finalDamage = PlayerInfo.Instance.applyAtk + weaponDamage;

                    if (mob.type != KillTarget.Boss)
                        mob.GetComponent<EnemyController>().GotDamage();

                    player.GiveDamage(mob, finalDamage, isCritical);

                    GameObject hitEff = Instantiate(isCritical ? player.slashHitCriticalEffect : player.slashHitEffect,
                        other.ClosestPointOnBounds(transform.position), mob.GetComponentInChildren<Canvas>().transform.rotation, mob.transform);
                    SoundManager.Instance.sounds["Player_AttackHit" + (UnityEngine.Random.Range(1,2)) + "_VFX"].Play();

                    Destroy(hitEff, 1);
                }
            }
            else if(other.GetComponent<PlayerInfo>() != null) //플레이어 피격
            {
                PlayerInfo player = other.GetComponent<PlayerInfo>();
                if (player.isInvinc) return;
                if (player.isDeath) return;

                float finalDamage;
                float seed = DateTime.Now.Millisecond + (player.statusController.maxExp) * Mathf.RoundToInt(UnityEngine.Random.Range(1, 100));

                if (player.isBlock && player.ProbCalc((int)seed, player.applyDef / 2))
                {
                    player.animationController.SetTrigger("isHit");
                    if (player.canStun)
                    {
                        player.isStunned = true;
                        player.canStun = false;
                    }
                    player.playerController.targetStamina -= 0.5f;
                    Debug.Log("Succeed Block");
                    finalDamage = thisMob.damage / 2;
                }
                else finalDamage = thisMob.damage;

                thisMob.GiveDamage(player, finalDamage);
                player.GetComponent<Rigidbody>().velocity = new Vector3(0, 3, -5);
                player.StartCoroutine(player.Invincibility());
                GameObject eff = Instantiate(player.hitEffect, Vector3.zero, player.GetComponentInChildren<Canvas>().transform.rotation, player.GetComponentInChildren<Canvas>().transform);
                eff.GetComponent<RectTransform>().localPosition = new Vector3(UnityEngine.Random.Range(-15f, 15f), UnityEngine.Random.Range(0f, 15f), 0);
                eff.GetComponentInChildren<TextMeshProUGUI>().text = finalDamage.ToString();
                SoundManager.Instance.sounds["Player_GotDamage" + (UnityEngine.Random.Range(1, 2)) + "_VOICE"].Play();
                Destroy(eff, 1);
            }
            PlayerInfo.Instance.statusController.statusUI.UpdateUI();
        }
    }
}
