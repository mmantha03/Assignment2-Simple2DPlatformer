using UnityEngine;

public class EnemyPatrol2D : MonoBehaviour
{
    public float leftX;
    public float rightX;
    public float speed = 1.4f;

    private int direction = 1;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (SimplePlatformerGame.Instance == null || !SimplePlatformerGame.Instance.IsPlaying)
        {
            return;
        }

        Vector3 position = transform.position;
        position.x += direction * speed * Time.deltaTime;

        if (position.x > rightX)
        {
            position.x = rightX;
            direction = -1;
        }
        else if (position.x < leftX)
        {
            position.x = leftX;
            direction = 1;
        }

        transform.position = position;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() != null && SimplePlatformerGame.Instance != null)
        {
            SimplePlatformerGame.Instance.RestartLevel();
        }
    }
}
