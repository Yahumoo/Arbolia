using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisappearObject : MonoBehaviour
{
    [SerializeField] Vector3 target;
    [SerializeField] float delay;
    float curtime;

    private void Start()
    {
        curtime = delay;
    }

    // Update is called once per frame
    void Update()
    {
        if(curtime < 0)
        {
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime);
        }
        curtime -= Time.deltaTime;
    }
}
