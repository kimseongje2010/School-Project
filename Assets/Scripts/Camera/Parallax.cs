using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private Vector2 parallaxFactor = new Vector2(0.5f, 1f);

    [SerializeField] private float tileWidth;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;

    private void Start()
    {
        if (cam == null)
            cam = Camera.main.transform;

        startPosition = transform.localPosition;
        cameraStartPosition = cam.position;
    }

    private void LateUpdate()
    {
        Vector3 delta = cam.position - cameraStartPosition;

        float x = -delta.x * (1f - parallaxFactor.x);
        float y = -delta.y * (1f - parallaxFactor.y);

        x = Mathf.Repeat(x, tileWidth) - tileWidth;

        transform.localPosition = startPosition +
            new Vector3(x, y, 0f);
    }
}