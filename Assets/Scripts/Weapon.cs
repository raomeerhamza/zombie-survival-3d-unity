using UnityEngine;

/// <summary>
/// Hitscan gun. Hold Left Mouse to shoot, R to reload.
/// Shots are raycasts from the centre of the camera.
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("Gun")]
    public int damage = 34;
    public float range = 80f;
    public float fireRate = 0.14f;        // seconds between shots
    public int magazineSize = 30;
    public float reloadTime = 1.6f;

    public int AmmoInMagazine { get; private set; }
    public int ReserveAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    float nextFireTime;
    float reloadEndTime;

    void Awake()
    {
        AmmoInMagazine = magazineSize;
        ReserveAmmo = 150;
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.State != GameState.Playing) return;

        if (IsReloading)
        {
            if (Time.time >= reloadEndTime) FinishReload();
            return;
        }

        if (GameInput.ReloadPressed() && AmmoInMagazine < magazineSize && ReserveAmmo > 0)
            StartReload();

        if (GameInput.FireHeld() && Time.time >= nextFireTime)
        {
            if (AmmoInMagazine > 0) Shoot();
            else StartReload();
        }
    }

    void Shoot()
    {
        nextFireTime = Time.time + fireRate;
        AmmoInMagazine--;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Zombie z = hit.collider.GetComponentInParent<Zombie>();
            if (z != null) z.TakeDamage(damage);
        }
    }

    void StartReload()
    {
        if (IsReloading || ReserveAmmo <= 0) return;
        IsReloading = true;
        reloadEndTime = Time.time + reloadTime;
    }

    void FinishReload()
    {
        IsReloading = false;
        int needed = magazineSize - AmmoInMagazine;
        int taken = Mathf.Min(needed, ReserveAmmo);
        AmmoInMagazine += taken;
        ReserveAmmo -= taken;
    }

    public void AddAmmo(int amount)
    {
        ReserveAmmo += amount;
    }
}
