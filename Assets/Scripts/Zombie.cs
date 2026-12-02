using UnityEngine;

/// <summary>
/// A zombie: walks straight towards the player, attacks when close,
/// and dies when its health reaches 0.
/// </summary>
public class Zombie : MonoBehaviour
{
    [Header("Zombie")]
    public int maxHealth = 100;
    public float moveSpeed = 2.6f;
    public float attackRange = 1.9f;
    public int attackDamage = 10;
    public float attackCooldown = 1.1f;

    int health;
    Transform player;
    PlayerHealth playerHealth;
    float nextAttackTime;
    bool dead;

    void Start()
    {
        health = maxHealth;
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (dead || player == null) return;
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.State != GameState.Playing) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;

        if (dist > attackRange)
        {
            Vector3 dir = toPlayer.normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
            if (dir.sqrMagnitude > 0.001f)
                transform.forward = Vector3.Lerp(transform.forward, dir, 6f * Time.deltaTime);
        }
        else if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            if (playerHealth != null) playerHealth.TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        health -= amount;
        if (health <= 0) Die();
    }

    void Die()
    {
        dead = true;
        if (GameManager.Instance != null) GameManager.Instance.OnZombieKilled();
        if (ZombieSpawner.Instance != null) ZombieSpawner.Instance.OnZombieDied();
        Destroy(gameObject);
    }
}
