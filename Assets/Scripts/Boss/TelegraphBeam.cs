using System.Collections;
using UnityEngine;

public class TelegraphBeam : MonoBehaviour
{
    [SerializeField] float flickerDuration = 9;
    [SerializeField] int flickerCnt = 9;
    [SerializeField] bool isABeam = true;

    void Start()
    {
        GameObject sprite = transform.GetChild(0).gameObject;
        
        if (isABeam)
        {
            LayerMask mask = LayerMask.GetMask("Wall", "Floor");
            RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, 100f, mask);
            sprite.transform.localPosition = new Vector3 (hit.distance / 2, 0);
            sprite.transform.localScale = new Vector3(hit.distance, 0.5f, 0);
        }
        sprite.SetActive(false);

        StartCoroutine(Flicker(sprite));
    }

    private IEnumerator Flicker(GameObject sprite)
    {
        SpriteRenderer renderer = sprite.GetComponent<SpriteRenderer>();
        for (int i = 0; i < flickerCnt; i++)
        {
            sprite.SetActive(!sprite.activeSelf);
            yield return new WaitForSeconds(flickerDuration / flickerCnt);
        }
    }
}
