using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform redBlock;
    public Transform blueBlock;

    public float padding = 1f;
    public float minSize = 5f;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        // Position camera at midpoint
        Vector3 midpoint = (redBlock.position + blueBlock.position) / 2f;
        transform.position = new Vector3(midpoint.x, midpoint.y, transform.position.z);

        // Calculate distance between blocks
        float distanceX = Mathf.Abs(redBlock.position.x - blueBlock.position.x);
        float distanceY = Mathf.Abs(redBlock.position.y - blueBlock.position.y);

        // Calculate required orthographic size
        float sizeX = distanceX / cam.aspect;
        float size = Mathf.Max(sizeX, distanceY) / 2f;

        cam.orthographicSize = Mathf.Max(size + padding, minSize);
    }
}


