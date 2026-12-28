using System.Collections;
using UnityEngine;

public class BossInit : MonoBehaviour
{
    [SerializeField] float cutsceneDuration = 1f;
    private Boss boss;

    private void Start()
    {
        boss = Boss.Instance;
        InitBoss();
    }

    public void InitBoss()
    {
        StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        yield return new WaitForSeconds(cutsceneDuration);

        boss.BeReady();
        
        yield return null;
    }
}