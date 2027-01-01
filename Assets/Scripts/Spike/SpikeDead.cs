using UnityEngine;

public class SpikeDead : MonoBehaviour
{
[SerializeField] private PlayerDead playerDead;
private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerDead.PlayerDie();
        }
    }
}
