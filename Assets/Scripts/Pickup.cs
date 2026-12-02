using UnityEngine;

/// <summary>Health or ammo pickup. Walk over it to collect.</summary>
public class Pickup : MonoBehaviour
{
    public enum Kind { Health, Ammo }
    public Kind kind = Kind.Health;
    public int amount = 40;

    bool collected;

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;
        collected = true;

        if (kind == Kind.Health)
        {
            PlayerHealth h = other.GetComponent<PlayerHealth>();
            if (h != null) h.Heal(amount);
        }
        else
        {
            Weapon w = other.GetComponentInChildren<Weapon>();
            if (w != null) w.AddAmmo(amount);
        }

        Destroy(gameObject);
    }
}
