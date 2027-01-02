using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    public static EnemyCounter Instance{get; private set;}

    private void Awake()
    {
        Instance = this;
    }
}
