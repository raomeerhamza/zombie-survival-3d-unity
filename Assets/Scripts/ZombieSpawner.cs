using UnityEngine;

/// <summary>
/// Spawns zombies in waves. Each wave has more zombies than the last.
/// Zombies are built from primitives in code, so no prefab files are needed.
/// </summary>
public class ZombieSpawner : MonoBehaviour
{
    public static ZombieSpawner Instance { get; private set; }

    [Header("Waves")]
    public float spawnInterval = 1.6f;
    public float timeBetweenWaves = 6f;
    public float spawnRadius = 24f;   // zombies appear near the edges of the arena

    public int Wave { get; private set; }
    public int ZombiesAlive { get; private set; }
    public int ZombiesLeftToSpawn { get; private set; }

    float nextSpawnTime;
    float nextWaveTime;
    bool waveActive;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        nextWaveTime = Time.time + 2f;
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.State != GameState.Playing) return;

        if (!waveActive)
        {
            if (Time.time >= nextWaveTime) StartWave();
            return;
        }

        if (ZombiesLeftToSpawn > 0 && Time.time >= nextSpawnTime)
        {
            SpawnZombie();
            ZombiesLeftToSpawn--;
            nextSpawnTime = Time.time + spawnInterval;
        }

        if (ZombiesLeftToSpawn == 0 && ZombiesAlive == 0)
        {
            waveActive = false;
            nextWaveTime = Time.time + timeBetweenWaves;
            if (gm != null) gm.OnWaveCleared(Wave);
        }
    }

    void StartWave()
    {
        Wave++;
        ZombiesLeftToSpawn = 3 + Wave * 2;   // wave 1 = 5, wave 2 = 7, ...
        waveActive = true;
        nextSpawnTime = Time.time;
    }

    public void OnZombieDied()
    {
        ZombiesAlive = Mathf.Max(0, ZombiesAlive - 1);
    }

    void SpawnZombie()
    {
        // Random point on a ring around the centre of the arena
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 pos = new Vector3(Mathf.Cos(angle) * spawnRadius, 0f, Mathf.Sin(angle) * spawnRadius);

        GameObject zombie = new GameObject("Zombie");
        zombie.transform.position = pos;

        // Body (capsule)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(zombie.transform, false);
        body.transform.localPosition = new Vector3(0f, 1f, 0f);
        SetColor(body, new Color(0.25f, 0.45f, 0.2f));   // zombie green

        // Head (box)
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.transform.SetParent(zombie.transform, false);
        head.transform.localPosition = new Vector3(0f, 2.05f, 0f);
        head.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
        SetColor(head, new Color(0.35f, 0.55f, 0.25f));

        // Arms stretched forward
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.transform.SetParent(zombie.transform, false);
            arm.transform.localPosition = new Vector3(0.35f * i, 1.45f, 0.45f);
            arm.transform.localScale = new Vector3(0.18f, 0.18f, 0.8f);
            SetColor(arm, new Color(0.25f, 0.45f, 0.2f));
        }

        Zombie z = zombie.AddComponent<Zombie>();
        // Later waves: slightly faster zombies
        z.moveSpeed = 2.6f + Mathf.Min(1.6f, Wave * 0.15f);

        ZombiesAlive++;
    }

    static void SetColor(GameObject g, Color c)
    {
        Renderer r = g.GetComponent<Renderer>();
        if (r == null) return;
        Material m = new Material(r.sharedMaterial);
        m.color = c;
        r.sharedMaterial = m;
    }
}
