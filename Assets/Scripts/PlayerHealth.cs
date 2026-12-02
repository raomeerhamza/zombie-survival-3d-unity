using UnityEngine;

/// <summary>Player health. Zombies damage the player; at 0 health the game is over.</summary>
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int Health { get; private set; }
    public float LastDamageTime { get; private set; } = -10f;

    void Awake()
    {
        Health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.State != GameState.Playing) return;
        if (Health <= 0) return;

        Health = Mathf.Max(0, Health - amount);
        LastDamageTime = Time.time;

        if (Health <= 0 && gm != null)
            gm.GameOver();
    }

    public void Heal(int amount)
    {
        Health = Mathf.Min(maxHealth, Health + amount);
    }
}
