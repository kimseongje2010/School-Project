using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public float maxHp = 100f;
    public float hp = 100f;
    public float damageMultiplier = 1f;
    public bool canBeDamaged = true;

    [SerializeField] private PlayerDead playerDead;
    [SerializeField] private float bulletDamage = 4f;
    [SerializeField] private float knockbackNormalForce = 30f;
    [SerializeField] private float knockbackVerticalForce = 30f;
    private Player_Movement player_Movement;

    private void Awake()
    {
        player_Movement = GetComponent<Player_Movement>();
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "BossRoom")
        {
            Boss.Instance.OnBossDeath += GiveImmune;
        }
    }

    private void GiveImmune()
    {
        canBeDamaged = false;
    }

    public void TakeBulletDamage(float mult = 1)
    {
        TakeDamage(bulletDamage);
    }

    public void TakeDamage(float damage)
    {
        if (canBeDamaged)
        {
            hp -= damage * damageMultiplier;

            if (hp <= 0)
            {
                playerDead.PlayerDie();
            }
        }
    }

    public void Knockback(Vector2 dir)
    {
        player_Movement.Knockback();
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.AddForce(-dir * knockbackNormalForce, ForceMode2D.Impulse);
        rb.AddForce(Vector2.up * knockbackVerticalForce, ForceMode2D.Impulse);
        // Debug.Log($"Knockback: {dir * knockbackNormalForce + Vector2.up * knockbackVerticalForce}");
    }

    public void Heal(float amount)
    {
        hp += amount;
        if (hp > maxHp)
        {
            hp = maxHp;
        }
    }
}
