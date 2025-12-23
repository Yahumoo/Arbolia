using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinimapMark : MonoBehaviour, IUpdatable
{
    private void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }

    private void OnDisable()
    {
        UpdateManager.Instance.Unregister(this);
    }
    public Transform target;
    public float height;

    // Update is called once per frame
    public void OnUpdate()
    {
        if (target == null) { 
            Destroy(this.gameObject);
            return;
        }

        transform.eulerAngles = new Vector3(90, Camera.main.transform.eulerAngles.y, 0);
        transform.position = target.transform.position + Vector3.up * height;
    }
}
