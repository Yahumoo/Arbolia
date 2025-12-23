using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobSpawner : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }

    public GameObject[] mobList;
    public int maxMobCount;
    public int mobCount;
    public float spawnRadius;
    public float checkRadius;
    public float respawnCooldown;
    public bool isSpawned = false;

    // Start is called before the first frame update
    void Start()
    {
        mobCount = transform.childCount;
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        if(mobCount < maxMobCount)
        {
            mobCount++;
            Invoke("SpawnMob", respawnCooldown);
        }
    }

    public Vector3 CheckPosition()
    {
        bool canSpawn = true;
        Vector3 result = Vector3.zero;

        Vector3 startPos = transform.position + 
            new Vector3(Random.Range(-spawnRadius, spawnRadius), 0, Random.Range(-spawnRadius, spawnRadius));
        var hits = Physics.RaycastAll(startPos, Vector3.down * 100);
        foreach (var hitInfo in hits)
        {
            result = hitInfo.point;
            RaycastHit[] spheres = Physics.SphereCastAll(hitInfo.point, checkRadius, Vector3.up, 0);
            foreach(var mHitInfo in spheres)
            {
                if (!mHitInfo.transform.CompareTag("Ground")) canSpawn = false;
            }
        }
        return canSpawn ? result : CheckPosition();
    }

    public void SpawnMob()
    {
        Vector3 spawnPos = CheckPosition() + Vector3.up * 2f;
        GameObject mob = Instantiate(mobList[Random.Range(0, mobList.Length)], spawnPos, 
            Quaternion.Euler(0, Random.Range(0, 360f), 0), transform);
        PlayerInfo.Instance.minimapController.ReloadMinimap();
    }
}
