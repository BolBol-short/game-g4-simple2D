using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private float despawnX = -15f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Vector2 nextPosition = rb.position + Vector2.left * GameManager.CurrentSpeed * Time.fixedDeltaTime;

        rb.MovePosition(nextPosition);

        if (nextPosition.x <= despawnX)
        {
            Destroy(gameObject);
        }
    }
}
