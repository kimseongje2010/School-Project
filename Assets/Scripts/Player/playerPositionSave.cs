using UnityEngine;

public class playerPositionSave : MonoBehaviour
{
    public static Vector3 playerPosition;
    void Start()
    {
        playerPosition = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        playerPosition = this.transform.position;
    }
}
