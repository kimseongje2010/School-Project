using System.Collections;
using UnityEngine;

public class BossInit : MonoBehaviour
{
    [SerializeField] private GameObject title;
    [SerializeField] private GameObject hiddenObjs;
    [SerializeField] private float cutsceneDuration = 5f;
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
        yield return new WaitForSeconds(cutsceneDuration - 1);

        boss.BeReady();
        
        yield return null;
    }
}