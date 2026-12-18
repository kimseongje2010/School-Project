using UnityEngine;

public class DroneExplosion : MonoBehaviour
{
    public GameObject newPrefab;
    int hp = 2;
    [SerializeField] private float damage = 10f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);
            
            Vector3 pos = this.transform.position;
            pos.z = -0.3f;
            GameObject ExplosionEffect = Instantiate(newPrefab) as GameObject;
            ExplosionEffect.transform.position = pos;
            Destroy(this.gameObject);
        }
        else if (collision.gameObject.CompareTag("Floor"))
        {
            Dead();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            hp -= 1;
        }
        else if (other.CompareTag("Swing"))
        {
            hp -= 2;
        }
        // else if (other.CompareTag("Player"))
        // {
        //     other.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);
        // }
    }

    void Update()
    {
        if (hp <= 0 )
        {
            Dead();
        }
    }

    void Dead()
    {
        Vector3 pos = this.transform.position;
        pos.z = -0.3f;
        GameObject ExplosionEffect = Instantiate(newPrefab) as GameObject;
        ExplosionEffect.transform.position = pos;
        Destroy(this.gameObject);
    }
}
