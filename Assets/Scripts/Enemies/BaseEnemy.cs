using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class BaseEnemy : MonoBehaviour
{
    protected SpriteRenderer sr;
    protected Animator anim;
    protected int health;

    [SerializeField] protected int maxHealth = 3;

    public virtual void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (maxHealth <= 0)
        {
            maxHealth = 3;
            Debug.LogWarning("BaseEnemy: maxHealth not set - defaulting to 3");
        }

        health = maxHealth;
    }

    public virtual void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            GameManager.Instance.enemyDeathSound.Play();
            Destroy(gameObject);
        }
    }
}