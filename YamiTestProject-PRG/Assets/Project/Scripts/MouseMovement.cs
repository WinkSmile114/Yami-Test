using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    Vector2 mousePosition;

    private void Start()
    {
        mousePosition = transform.position;
    }

    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        transform.position = Vector3.Lerp(transform.position, mousePosition, moveSpeed * Time.deltaTime);
    }
}
