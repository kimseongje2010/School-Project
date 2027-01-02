using UnityEngine;

public class EndText : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float initY;

    private void Start()
    {
        transform.position = new Vector3(transform.position.x, initY, transform.position.z);
    }

    void Update()
    {
        transform.position += speed * Time.deltaTime * Vector3.up;
    }
}
