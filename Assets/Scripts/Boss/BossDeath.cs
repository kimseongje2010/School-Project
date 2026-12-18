using UnityEngine;
using UnityEngine.SceneManagement;

public class BossDeath : MonoBehaviour
{
    [SerializeField] private AnimationCurve fadeCurve;
    [SerializeField] private GameObject fadeOutObj;
    [SerializeField] private GameObject effect;
    [SerializeField] private float fadeStartDelay;
    [SerializeField] private float fadeDuration;
    private SpriteRenderer sr;
    private Boss boss;
    private float t = 0;
    private bool isTriggered = false;

    private void Awake()
    {
        boss = GetComponent<Boss>();
    }

    private void Start()
    {
        boss.OnBossDeath += Die;
        sr = fadeOutObj.GetComponent<SpriteRenderer>();
        sr.color = Color.clear;
    }

    private void Update()
    {
        if (isTriggered)
        {
            t += Time.deltaTime;
            sr.color = new Color(1f, 1f, 1f, fadeCurve.Evaluate(t / fadeDuration - fadeStartDelay));
            if (t > fadeDuration)
            {
                SceneManager.LoadScene("EndingScene");
            }
        }
    }

    public void Die()
    {
        effect.SetActive(true);
        fadeOutObj.SetActive(true);
        isTriggered = true;
    }
}
