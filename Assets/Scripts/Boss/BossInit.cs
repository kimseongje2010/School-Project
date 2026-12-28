using System.Collections;
using UnityEngine;

public class BossInit : MonoBehaviour
{
    private Boss boss;

    private void Start()
    {
        boss = Boss.Instance;
    }

    public void InitBoss()
    {
        
    }

    private IEnumerator Init()
    {
        yield return null;
    }
}