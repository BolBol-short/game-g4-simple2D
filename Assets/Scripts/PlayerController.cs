using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Awake()
    {
        if (!TryGetComponent(out rb))
        {
            // Keep the player controllable if a scene instance is missing its
            // serialized body component.
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 4f;
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }

        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // No flipping while paused
        if (Time.timeScale == 0f) return;

        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool mouseClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        // Clicking a UI button (like the pause button) should not flip the player
        if (mouseClicked && EventSystem.current.IsPointerOverGameObject())
        {
            mouseClicked = false;
        }

        if (spacePressed || mouseClicked)
        {
            FlipGravity();
        }
    }

    // Switch between floor and ceiling
    void FlipGravity()
    {
        rb.gravityScale = -rb.gravityScale;
        sr.flipY = rb.gravityScale < 0f;
    }

    // Saw (trigger collider)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Obstacle>() != null)
        {
            Die();
        }
    }

    // Log (solid collider): standing on it is ok, hitting its side kills
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Obstacle>() == null) return;

        Vector2 normal = collision.GetContact(0).normal;
        if (Mathf.Abs(normal.x) > 0.5f)
        {
            Die();
        }
    }

    void Die()
    {
        SceneManager.LoadScene("GameOver");
    }
}
