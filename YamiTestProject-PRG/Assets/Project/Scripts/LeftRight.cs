using UnityEngine;

public class LeftRight : MonoBehaviour
{
    public float RangeOfMovement = 9.5f;
    public float moveSpeed = 2f;

    private float startX;
    private int direction = 1;
    private Rigidbody2D lastCollidedRigidbody;

    private void Start()
    {
        startX = transform.position.x;
    }

    private void Update()
    {
        if (RangeOfMovement <= 0f)
            return;

        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;

        float offset = transform.position.x - startX;

        if (offset >= RangeOfMovement)
        {
            direction = -1;
            transform.position = new Vector3(startX + RangeOfMovement, transform.position.y, transform.position.z);
        }
        else if (offset <= -RangeOfMovement)
        {
            direction = 1;
            transform.position = new Vector3(startX - RangeOfMovement, transform.position.y, transform.position.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        lastCollidedRigidbody = collision.GetComponent<Rigidbody2D>();

        if (lastCollidedRigidbody != null)
        {
            Debug.Log("Collided with: " + GetObjectName(collision.gameObject));
        }
    }

    private string GetObjectName(GameObject target)
    {
        return target.name;
    }
}
