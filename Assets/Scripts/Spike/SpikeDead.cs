using UnityEngine;

public class SpikeDead : MonoBehaviour
{
private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth component = collision.gameObject.GetComponent<PlayerHealth>();
            component.Knockback(collision.GetContact(0).normal);
            component.TakeDamage(2f);
        }
    }
}
