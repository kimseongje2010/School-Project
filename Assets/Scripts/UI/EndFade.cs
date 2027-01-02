using UnityEngine;

public class EndFade : MonoBehaviour
{
    [SerializeField] private float duration = 1f;
    [SerializeField] private SpriteRenderer r;
    private float t = 0;

    private void FixedUpdate()
    {
        t += Time.fixedDeltaTime;
        r.color = new Color(1, 1, 1, 1 - t / duration);
    }
}
