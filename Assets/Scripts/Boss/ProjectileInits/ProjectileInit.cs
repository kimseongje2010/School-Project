using System;
using UnityEngine;

public interface IProjectileInit
{
    void Initialize(GameObject obj, Vector3 direction, float speed);
}
