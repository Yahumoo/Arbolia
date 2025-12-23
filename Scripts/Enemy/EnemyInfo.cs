using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    Alive,
    Dead,
    Counter
}

public class EnemyInfo : MonoBehaviour
{
    public EnemyState state = EnemyState.Alive;
    public KillTarget type;

    public string mobName;

    public float health;
    public float maxHealth;

    public int exp;
    public float damage;

    public float stopTime;
    public bool isStop;
    public bool canCounter;
    public Material mat;
    public float counterTime;

    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;
    }

    public void GiveDamage(PlayerInfo player, float amount)
    {
        if (player.health - amount >= 0)
        {
            player.health -= amount;
        }
        else 
        {
            player.health = 0;
        }

        PlayerInfo.Instance.UpdateHealthBar();
    }

    public void CounterTrigger()
    {
        StartCoroutine(CounterColorCoroutine());
    }

    public void ActivateIndicator(int index)
    {
        Vector3 pos = new Vector3(0, 0 , 70);
        if(index == 1)
        {
            RaycastHit[] hitInfo = Physics.RaycastAll(transform.position + Vector3.up * 1.5f, transform.forward, 17f);
            pos = new Vector3(transform.position.x, 0, transform.position.z) + new Vector3(transform.forward.x, 0, transform.forward.z) * 17;
            foreach(var hit in hitInfo)
            {
                if (hit.transform.CompareTag("Wall"))
                {
                    Vector3 newPos = hit.collider.ClosestPoint(transform.position);
                    pos = new Vector3(newPos.x, 0, newPos.z);
                }
            }

            Instantiate(GetComponent<BossController>().indicators[index], pos, Quaternion.Euler(90, transform.eulerAngles.y, 0));
        }
        else if(index == 2)
        {
            pos = new Vector3(0, 0, 27);
            Instantiate(GetComponent<BossController>().indicators[index], pos, Quaternion.Euler(90, transform.eulerAngles.y, 0));
        }
        else
        {
            GameObject obj = Instantiate(GetComponent<BossController>().indicators[index], pos, Quaternion.Euler(0, transform.eulerAngles.y, 0), transform);
            obj.transform.localPosition = new Vector3(0, 0, 70);
        }
    }

    IEnumerator CounterColorCoroutine()
    {
        canCounter = true;
        mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, 1.0f);

        float time = 0;

        while(time <= counterTime)
        {
            float finalTime = time / counterTime;
            mat.color = Color.Lerp(mat.color, new Color(mat.color.r, mat.color.g, mat.color.b, 1 - finalTime), finalTime);
            time += Time.deltaTime;
            yield return null;
        }
        mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, 0.0f);
        canCounter = false;
    }

    public IEnumerator CounterSuccessCoroutine()
    {
        canCounter = false;
        isStop = true;
        mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, 0.0f);
        GetComponent<BossController>().horseAnim.SetBool("isCountered", true);
        StartCoroutine(SlowMotionCoroutine());
        float time = stopTime;
        while(time > 0)
        {
            time -= Time.deltaTime;
            yield return null;
        }

        GetComponent<BossController>().horseAnim.SetBool("isCountered", false);
        if(GetComponent<BossController>().nowSkill is Rush) (GetComponent<BossController>().nowSkill as Rush).RushEnd();
        yield return new WaitForSeconds(2f);

        isStop = false;
    }

    IEnumerator SlowMotionCoroutine()
    {
        Time.timeScale = 0.02f;
        Time.fixedDeltaTime = Time.timeScale * 0.02f;
        yield return new WaitForSecondsRealtime(1f);
        while (Time.timeScale < 1f)
        {
            Time.timeScale = Mathf.Lerp(Time.timeScale, Time.timeScale + Time.unscaledDeltaTime, Time.timeScale * 4);
            Time.fixedDeltaTime = Time.timeScale * 0.02f;
            yield return null;
        }
        Time.timeScale = 1;
        Time.fixedDeltaTime = 0.02f;
    }

    public void AudioInEvent(string _name)
    {
        SoundManager.Instance.AudioInEvent(_name);
    }
}
