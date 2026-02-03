using UnityEngine;

public class ObstacleTrigger : MonoBehaviour
{
    public Animator animator;
    public bool gameNotPaused = true;

    void Start()
    {
        animator.SetBool("Hide", false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "player" && gameNotPaused == true)
    {
            GameObject o = gameObject;
            if (o.GetComponent<LeftRight>() != null)
            {
                o.GetComponent<LeftRight>().RangeOfMovement = 0;
            }
            animator.SetBool("Hide", true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        GameObject o = gameObject;
        if (o.GetComponent<LeftRight>() != null)
        {
            o.GetComponent<LeftRight>().RangeOfMovement = 9.5f;
        }

        animator.SetBool("Hide", false);
    }

}
