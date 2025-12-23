using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinimapController : MonoBehaviour, IUpdatable
{
    [SerializeField] Transform minimapMarkParent;
    [SerializeField] Camera minimapCam;
    public GameObject playerIcon;
    public GameObject dungeonIcon;
    public GameObject questIcon;
    public GameObject enemyIcon;
    public GameObject bossIcon;

    // Start is called before the first frame update
    void Start()
    {
        ReloadMinimap();
    }

    // Update is called once per frame
    public void OnUpdate()
    {
        if(GameObject.FindGameObjectWithTag("MainCanvas") != null && minimapMarkParent == null)
        {
            minimapMarkParent = transform.Find("MinimapMarks").transform;
        }
        minimapCam.transform.position = PlayerInfo.Instance.transform.position + Vector3.up * 100;
        minimapCam.transform.eulerAngles = new Vector3(90, Camera.main.transform.eulerAngles.y, 0);
    }

    public void ReloadMinimap()
    {
        for(int i = 0; i< minimapMarkParent.childCount; i++)
        {
            Destroy(minimapMarkParent.GetChild(i).gameObject);
        }

        GameObject p_obj = Instantiate(playerIcon, transform.position + Vector3.up * 60, playerIcon.transform.rotation, minimapMarkParent);
        p_obj.GetComponent<MinimapMark>().target = PlayerInfo.Instance.transform;
        p_obj.GetComponent<MinimapMark>().height = 60;
        foreach (var npc in GameObject.FindGameObjectsWithTag("NPC"))
        {
            GameObject obj = Instantiate(questIcon, npc.transform.position + Vector3.up * 50, questIcon.transform.rotation, minimapMarkParent);
            obj.GetComponent<MinimapMark>().target = npc.transform;
            obj.GetComponent<MinimapMark>().height = 50;
        }
        foreach(var enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            GameObject obj = Instantiate(enemyIcon, enemy.transform.position + Vector3.up * 50, enemyIcon.transform.rotation, minimapMarkParent);
            obj.GetComponent<MinimapMark>().target = enemy.transform;
            obj.GetComponent<MinimapMark>().height = 50;
        }
        foreach (var dungeon in GameObject.FindGameObjectsWithTag("Portal"))
        {
            GameObject obj = Instantiate(dungeonIcon, dungeon.transform.position + Vector3.up * 50, dungeonIcon.transform.rotation, minimapMarkParent);
            obj.GetComponent<MinimapMark>().target = dungeon.transform;
            obj.GetComponent<MinimapMark>().height = 50;
        }
        foreach (var boss in GameObject.FindGameObjectsWithTag("Boss"))
        {
            GameObject obj = Instantiate(bossIcon, boss.transform.position + Vector3.up * 50, bossIcon.transform.rotation, minimapMarkParent);
            obj.GetComponent<MinimapMark>().target = boss.transform;
            obj.GetComponent<MinimapMark>().height = 50;
        }
    }
}
