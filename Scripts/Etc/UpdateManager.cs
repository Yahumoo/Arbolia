using System.Collections.Generic;
using UnityEngine;

public interface IUpdatable
{
    void OnUpdate();
}

public class UpdateManager : MonoBehaviour
{
    private static UpdateManager instance;

    public static UpdateManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("UpdateManager");
                instance = go.AddComponent<UpdateManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    // IUpdatable 인터페이스를 구현한 객체들의 리스트
    private List<IUpdatable> updatables = new List<IUpdatable>();   
    private List<IUpdatable> m_updatables = new List<IUpdatable>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public void ClearBeforeLoad()
    {
        updatables.Clear();
    }

    // 매 프레임마다 IUpdatable 객체들의 Update 메서드를 호출
    private void Update()
    {
        if (GameManager.Instance.isLoadComplete)
        {
            for (int i = 0; i < updatables.Count; i++)
            {
                updatables[i].OnUpdate();
            }
        }
        else if (!GameManager.Instance.isGameStart)
        {
            for (int i = 0; i < m_updatables.Count; i++)
            {
                m_updatables[i].OnUpdate();
            }
        }
    }

    // IUpdatable 객체를 추가
    public void Register(IUpdatable updatable)
    {
        if (!updatables.Contains(updatable))
        {
            updatables.Add(updatable);
        }
    }

    // IUpdatable 객체를 제거
    public void Unregister(IUpdatable updatable)
    {
        if (updatables.Contains(updatable))
        {
            updatables.Remove(updatable);
        }
    }

    public void m_Register(IUpdatable updatable)
    {
        if (!m_updatables.Contains(updatable))
        {
            m_updatables.Add(updatable);
        }
    }

    // IUpdatable 객체를 제거
    public void m_Unregister(IUpdatable updatable)
    {
        if (m_updatables.Contains(updatable))
        {
            m_updatables.Remove(updatable);
        }
    }
}
