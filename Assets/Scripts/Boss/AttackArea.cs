using System.Collections;
using UnityEngine;

public class AttackArea : MonoBehaviour
{
    [SerializeField] private GameObject telegraphObj;
    [SerializeField] private float damage;
    private Collider2D col;
    [SerializeField] private MeshRenderer ren;
    private float telegraphDuration;
    private bool didDamagePlayer;

    void Awake()
    {
        col = GetComponent<Collider2D>();

        col.enabled = false;
        ren.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject tmp = other.gameObject;
        if(tmp.TryGetComponent(out PlayerHealth comp) && !didDamagePlayer)
        {
            comp.TakeDamage(damage);
            didDamagePlayer = true;
        }
    }

    public void Initialize(float telegraphDuration, Vector2 position, Vector2 scale)
    {
        this.telegraphDuration = telegraphDuration;
        transform.position = new Vector3(position.x, position.y, transform.position.z);
        transform.localScale = new Vector3(scale.x, scale.y, transform.localScale.z);

        StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        GameObject tmp = Instantiate(telegraphObj, transform.position, transform.rotation);
        tmp.transform.localScale = transform.localScale;
        yield return new WaitForSeconds(telegraphDuration);
        col.enabled = true;
        ren.enabled = true;
    }
}
