using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, GameOver }

/// <summary>
/// Holds the game state, kill count, HUD (health, ammo, wave, crosshair)
/// and the game-over screen. Also drops a health + ammo pickup after each wave.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; }
    public int Kills { get; private set; }

    PlayerHealth playerHealth;
    Weapon weapon;

    GUIStyle hudStyle, titleStyle, textStyle, buttonStyle, crosshairStyle;

    void Awake()
    {
        Instance = this;
        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            playerHealth = p.GetComponent<PlayerHealth>();
            weapon = p.GetComponentInChildren<Weapon>();
        }
    }

    void Update()
    {
        if (State == GameState.GameOver && GameInput.RestartPressed())
            Restart();
    }

    // ---------- game events ----------

    public void OnZombieKilled()
    {
        Kills++;
    }

    public void OnWaveCleared(int wave)
    {
        // Reward: one health pack and one ammo box at random spots
        SpawnPickup(Pickup.Kind.Health, new Color(0.9f, 0.15f, 0.15f), 40);
        SpawnPickup(Pickup.Kind.Ammo, new Color(0.95f, 0.75f, 0.15f), 90);
    }

    public void GameOver()
    {
        if (State != GameState.Playing) return;
        State = GameState.GameOver;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void SpawnPickup(Pickup.Kind kind, Color color, int amount)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = kind + "Pickup";
        g.transform.position = new Vector3(Random.Range(-18f, 18f), 0.6f, Random.Range(-18f, 18f));
        g.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);

        Renderer r = g.GetComponent<Renderer>();
        Material m = new Material(r.sharedMaterial);
        m.color = color;
        r.sharedMaterial = m;

        Collider col = g.GetComponent<Collider>();
        col.isTrigger = true;
        // Make the trigger a bit bigger so it is easy to walk over
        BoxCollider box = col as BoxCollider;
        if (box != null) box.size = new Vector3(1.6f, 1.6f, 1.6f);

        Pickup p = g.AddComponent<Pickup>();
        p.kind = kind;
        p.amount = amount;
    }

    // ---------- UI ----------

    void BuildStyles()
    {
        if (hudStyle != null) return;
        int s = Mathf.Max(14, Screen.height / 30);

        hudStyle = new GUIStyle(GUI.skin.label) { fontSize = s, fontStyle = FontStyle.Bold };
        hudStyle.normal.textColor = Color.white;

        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = s * 3, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        titleStyle.normal.textColor = new Color(1f, 0.3f, 0.25f);

        textStyle = new GUIStyle(GUI.skin.label) { fontSize = s * 3 / 2, alignment = TextAnchor.MiddleCenter };
        textStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = s * 3 / 2 };

        crosshairStyle = new GUIStyle(GUI.skin.label) { fontSize = s, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        crosshairStyle.normal.textColor = Color.white;
    }

    void OnGUI()
    {
        BuildStyles();

        // Damage flash
        if (playerHealth != null && Time.time - playerHealth.LastDamageTime < 0.35f)
        {
            GUI.color = new Color(1f, 0f, 0f, 0.25f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        // Crosshair
        GUI.Label(new Rect(Screen.width / 2f - 15, Screen.height / 2f - 15, 30, 30), "+", crosshairStyle);

        // Health bar (top-left)
        if (playerHealth != null)
        {
            float pct = (float)playerHealth.Health / playerHealth.maxHealth;
            GUI.Label(new Rect(20, 15, 300, 30), "Health: " + playerHealth.Health, hudStyle);
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(new Rect(20, 15 + hudStyle.fontSize + 6, 260, 18), Texture2D.whiteTexture);
            GUI.color = pct > 0.3f ? new Color(0.3f, 0.9f, 0.3f) : new Color(0.95f, 0.25f, 0.2f);
            GUI.DrawTexture(new Rect(20, 15 + hudStyle.fontSize + 6, 260 * pct, 18), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        // Wave + zombies + kills (top-right)
        int wave = ZombieSpawner.Instance != null ? ZombieSpawner.Instance.Wave : 0;
        int left = ZombieSpawner.Instance != null
            ? ZombieSpawner.Instance.ZombiesAlive + ZombieSpawner.Instance.ZombiesLeftToSpawn : 0;
        string info = "Wave: " + wave + "   Zombies: " + left + "   Kills: " + Kills;
        GUI.Label(new Rect(Screen.width - 520, 15, 500, 30), info, hudStyle);

        // Ammo (bottom-right)
        if (weapon != null)
        {
            string ammo = weapon.IsReloading
                ? "Reloading..."
                : "Ammo: " + weapon.AmmoInMagazine + " / " + weapon.ReserveAmmo;
            GUI.Label(new Rect(Screen.width - 320, Screen.height - 50, 300, 35), ammo, hudStyle);
        }

        // Controls help (bottom-left)
        GUI.Label(new Rect(20, Screen.height - 45, 900, 30),
            "WASD = move   Shift = sprint   Space = jump   Mouse = aim   Click = shoot   R = reload", hudStyle);

        // Game over screen
        if (State != GameState.GameOver) return;

        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float cx = Screen.width / 2f, cy = Screen.height / 2f;
        GUI.Label(new Rect(cx - 500, cy - 170, 1000, 120), "YOU DIED", titleStyle);
        GUI.Label(new Rect(cx - 500, cy - 50, 1000, 60),
            "You survived to Wave " + wave + " with " + Kills + " kills.", textStyle);
        if (GUI.Button(new Rect(cx - 130, cy + 40, 260, 70), "Play Again (Enter)", buttonStyle))
            Restart();
    }
}
