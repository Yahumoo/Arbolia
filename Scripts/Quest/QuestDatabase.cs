using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestDatabase : Singleton<QuestDatabase>
{
    public List<Quest> QuestDB = new List<Quest>();
}
