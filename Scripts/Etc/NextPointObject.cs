using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextPointObject : MonoBehaviour
{
    EnemyInfo enemy;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(0, -10, 60);       
    }

    // Update is called once per frame
    void Update()
    {
        if(enemy == null)
        {
            enemy = GameObject.FindGameObjectWithTag("Boss").GetComponent<EnemyInfo>();
        }
        else
        {
            if (enemy.state == EnemyState.Dead) transform.position = Vector3.Lerp(transform.position, new Vector3(0, 0, 60), Time.deltaTime);
        }
    }
}
