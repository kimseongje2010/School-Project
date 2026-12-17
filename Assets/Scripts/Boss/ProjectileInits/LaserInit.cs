using System;
using UnityEngine;

public class LaserInit : MonoBehaviour, IProjectileInit
{
    public void Initialize(GameObject obj, Vector3 direction, float speed)
    {
        LaserBeam component = obj.GetComponent<LaserBeam>();

        component.Shoot(direction);
    }
}
