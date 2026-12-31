using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class AttackAreaSpawnData
{
    public Vector2 position;
    public Vector2 scale;
    public float duration;
}

public class BossAreaAttack : MonoBehaviour
{
    [SerializeField] private GameObject obj;
    [SerializeField] private AttackAreaSpawnData[] data;

    private IEnumerator Attack(float t)
    {
        int len = data.Length;
        for (int i = 0; i < len; i++)
        {
            GameObject tmp = Instantiate(obj);
            AttackArea comp = tmp.GetComponent<AttackArea>();
            AttackAreaSpawnData d = data[i];
            
            comp.Initialize(t, d.position, d.scale);

            if (d.duration != 0)
            {
                yield return new WaitForSeconds(d.duration);
            }
        }
        
        yield return null;
    }

    public void PrepareAttack()
    {
        
    }

    public void StartAttack(float t)
    {
        StartCoroutine(Attack(t));
    }
    
    public void EndAttack()
    {
        
    }
}
