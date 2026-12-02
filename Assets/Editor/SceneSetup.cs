using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// One-click scene builder: Tools > Zombie Survival 3D > Build Game Scene
/// Creates the arena, the FPS player, lighting, spawner and game manager.
/// </summary>
public static class SceneSetup
{
    const string ScenePath = "Assets/Scenes/ZombieSurvival3D.unity";

    [MenuItem("Tools/Zombie Survival 3D/Build Game Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---- Atmosphere: dark evening + fog ----
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.12f, 0.13f, 0.16f);
        RenderSettings.fogDensity = 0.02f;
        RenderSettings.ambientLight = new Color(0.35f, 0.35f, 0.4f);

        Light sun = Object.FindFirstObjectByType<Light>();
        if (sun != null)
        {
            sun.color = new Color(1f, 0.75f, 0.55f);
            sun.intensity = 0.9f;
            sun.transform.rotation = Quaternion.Euler(35f, -30f, 0f);
        }

        // ---- Ground ----
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(6f, 1f, 6f);   // 60 x 60 arena
        SetColor(ground, new Color(0.22f, 0.25f, 0.2f));

        // ---- Boundary walls ----
        MakeBox("Wall_North", new Vector3(0f, 2f, 30f), new Vector3(62f, 4f, 1f), new Color(0.3f, 0.3f, 0.32f));
        MakeBox("Wall_South", new Vector3(0f, 2f, -30f), new Vector3(62f, 4f, 1f), new Color(0.3f, 0.3f, 0.32f));
        MakeBox("Wall_East", new Vector3(30f, 2f, 0f), new Vector3(1f, 4f, 62f), new Color(0.3f, 0.3f, 0.32f));
        MakeBox("Wall_West", new Vector3(-30f, 2f, 0f), new Vector3(1f, 4f, 62f), new Color(0.3f, 0.3f, 0.32f));

        // ---- Obstacles / cover (crates) ----
        Color crate = new Color(0.45f, 0.32f, 0.18f);
        MakeBox("Crate1", new Vector3(6f, 0.75f, 8f), new Vector3(1.5f, 1.5f, 1.5f), crate);
        MakeBox("Crate2", new Vector3(7.6f, 0.75f, 8f), new Vector3(1.5f, 1.5f, 1.5f), crate);
        MakeBox("Crate3", new Vector3(-9f, 0.75f, -6f), new Vector3(1.5f, 1.5f, 1.5f), crate);
        MakeBox("Crate4", new Vector3(-4f, 1.25f, 14f), new Vector3(2.5f, 2.5f, 2.5f), crate);
        MakeBox("Crate5", new Vector3(12f, 0.75f, -12f), new Vector3(1.5f, 1.5f, 1.5f), crate);
        MakeBox("Crate6", new Vector3(0f, 0.75f, -16f), new Vector3(1.5f, 1.5f, 1.5f), crate);
        MakeBox("Crate7", new Vector3(-14f, 1.25f, 10f), new Vector3(2.5f, 2.5f, 2.5f), crate);
        MakeBox("Crate8", new Vector3(16f, 1.25f, 4f), new Vector3(2.5f, 2.5f, 2.5f), crate);

        // ---- Player (FPS) ----
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.1f, 0f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.4f; cc.center = Vector3.zero;

        // Camera as a child of the player (head height)
        Camera cam = Camera.main;
        GameObject camGo;
        if (cam == null)
        {
            camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        else camGo = cam.gameObject;
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0f, 0.7f, 0f);
        camGo.transform.localRotation = Quaternion.identity;

        PlayerController pc = player.AddComponent<PlayerController>();
        pc.cameraTransform = camGo.transform;
        player.AddComponent<PlayerHealth>();
        camGo.AddComponent<Weapon>();

        // ---- Game systems ----
        new GameObject("ZombieSpawner").AddComponent<ZombieSpawner>();
        new GameObject("GameManager").AddComponent<GameManager>();

        // ---- Save scene + add to build settings ----
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Zombie Survival 3D",
            "Scene created and saved.\n\nPress the Play button to start the game!\n\nWASD = move, Mouse = aim, Click = shoot, R = reload.", "OK");
    }

    static void MakeBox(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.position = pos;
        g.transform.localScale = scale;
        SetColor(g, color);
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
