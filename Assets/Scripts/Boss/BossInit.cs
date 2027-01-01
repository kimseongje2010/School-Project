using System.Collections;
using UnityEngine;

public class BossInit : MonoBehaviour
{
    [SerializeField] private GameObject title;
    [SerializeField] private GameObject[] hiddenObjs;
    [SerializeField] private float titleDelay = 2f;
    [SerializeField] private float titleDuration = 3f;
    [SerializeField] private float waitBeforeStart = 1f;
    private Boss boss;

    private void Start()
    {
        boss = Boss.Instance;

        title.SetActive(false);

        foreach (GameObject obj in hiddenObjs)
        {
            obj.SetActive(false);
        }

        InitBoss();
    }

    public void InitBoss()
    {
        StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        yield return new WaitForSeconds(titleDelay);
        title.SetActive(true);

        yield return new WaitForSeconds(titleDuration);
        title.SetActive(false);

        foreach (GameObject obj in hiddenObjs)
        {
            obj.SetActive(true);
        }

        yield return new WaitForSeconds(waitBeforeStart);

        boss.BeReady();
        
        yield return null;
    }
}