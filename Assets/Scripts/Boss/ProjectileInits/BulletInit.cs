using System;
using UnityEngine;

public class BulletInit : MonoBehaviour, IProjectileInit
{
    public void Initialize(GameObject obj, Vector3 direction, float speed)
    {
        EnemyBullet enemyBullet = obj.GetComponent<EnemyBullet>();

        enemyBullet.SetSpeed(speed);
        enemyBullet.SetDirection(direction);
    }
}