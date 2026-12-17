using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    [SerializeField] private GameObject tip;
    [SerializeField] private float damage;
    private LineRenderer lr;
    private Vector3 dir;
    private bool didHitPlayer = false;
    private bool isOn = false;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.enabled = false;
    }

    void Start()
    {
        tip.SetActive(false);
    }

    private void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir);
        if (isOn && hit)
        {
            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, hit.point);
            lr.enabled = true;
            tip.transform.position = hit.point;
            tip.SetActive(true);

            if (!didHitPlayer && hit.collider.gameObject.TryGetComponent(out PlayerHealth component))
            {
                Debug.Log("laser beam hit player!");
                component.TakeDamage(damage);
                didHitPlayer = true;
            }
        }
    }

    public void Shoot(Vector2 to)
    {
        dir = to;
        isOn = true;
    }
}
