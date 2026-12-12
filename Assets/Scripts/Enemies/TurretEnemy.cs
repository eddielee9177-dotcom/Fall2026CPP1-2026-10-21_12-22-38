using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class TurretEnemy : BaseEnemy
{
    [SerializeField] private float fireRate = 1.5f;
    [SerializeField] private float detectionRange = 6f;

    private float timeSinceLastShot = 0f;
    private Shoot shoot;
    private Transform player;

    public override void Start()
    {
        base.Start();

        shoot = GetComponent<Shoot>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        if (fireRate <= 0)
        {
            fireRate = 1.5f;
            Debug.LogWarning("TurretEnemy: fireRate not set - defaulting to 1.5");
        }
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (player == null)
        {
            return;
        }

        timeSinceLastShot += Time.deltaTime;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            sr.flipX = player.position.x < transform.position.x;

            if (timeSinceLastShot >= fireRate)
            {
                shoot.Fire();
                timeSinceLastShot = 0f;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}