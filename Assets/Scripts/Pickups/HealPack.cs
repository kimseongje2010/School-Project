using Unity.VisualScripting;
using UnityEngine;

public class HealPack : MonoBehaviour
{
    [SerializeField] private float amount = 50f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerHealth component))
        {
            component.Heal(amount);
            Destroy(gameObject);
        }
    }
}
