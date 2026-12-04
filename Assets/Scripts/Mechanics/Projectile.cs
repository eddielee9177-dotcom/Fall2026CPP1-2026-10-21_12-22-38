using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 3.0f;
    [SerializeField] private ProjectileFaction faction = ProjectileFaction.Player;
    [SerializeField] private int damage = 1;

    void Start()
    {
        Destroy(gameObject, lifetime);

        if (faction == ProjectileFaction.Player)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), player.GetComponent<Collider2D>());
            }
        }
    }

    public void SetVelocity(Vector2 velocity)
    {
        GetComponent<Rigidbody2D>().linearVelocity = velocity;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (faction == ProjectileFaction.Player)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                return;
            }

            if (collision.gameObject.CompareTag("Enemy"))
            {
                BaseEnemy enemy = collision.gameObject.GetComponent<BaseEnemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }
        else
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                return;
            }

            if (collision.gameObject.CompareTag("Player"))
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.lives--;
                }
            }
        }

        Destroy(gameObject);
    }
}

public enum ProjectileFaction
{
    Player,
    Enemy
}