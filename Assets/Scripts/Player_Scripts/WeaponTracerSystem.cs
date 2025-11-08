using System;
using UnityEngine;
using CodeMonkey;
using CodeMonkey.Utils;

public class WeaponTracerSystem : MonoBehaviour
{
    public static event Action OnEnemyDestroyed;

    [SerializeField] private PlayeAimWeapons playerAimWeapons;
    [SerializeField] private Material weaponTracerMaterial;
    //[SerializeField] private EnemyHealthSystem enemyPrefab;

    private int enemyDestroyed = 0;

    private void Awake()
    {
        //EnemyHealthSystem enemyScript = enemyPrefab;
    }

    private void Start()
    {
        playerAimWeapons.OnShoot += PlayerAimWeapons_OnShoot;
    }

    

    // 🔫 On player shoot event
    private void PlayerAimWeapons_OnShoot(object sender, PlayeAimWeapons.OnShootEventArgs e)
    {
        // Calculate direction and ray origin
        Vector3 shootDir = (e.shootPosition - e.gunEndPosition).normalized;
        Vector3 rayOrigin = e.gunEndPosition + shootDir * 0.2f; // small offset forward

        float shootDistance = 50f;
        int mask = LayerMask.GetMask("Enemy"); // Only detect enemies

        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, shootDir, shootDistance, mask);
        Debug.DrawRay(rayOrigin, shootDir * shootDistance, Color.red, 1f);

        if (hit.collider != null)
        {
            Debug.Log($"Hit: {hit.collider.name} at {hit.point}");

            if (hit.collider.CompareTag("Enemy"))
            {
                EnemyHealthSystem enemyScript = hit.collider.GetComponent<EnemyHealthSystem>();

                if (enemyScript != null)
                {
                    // 💥 Damage System
                    int health = enemyScript.GetEnemyHealth();
                    int damageAmount = UnityEngine.Random.Range(10, 30);
                    bool isCriticalHit = UnityEngine.Random.Range(1, 100) < 30;

                    if (isCriticalHit)
                        damageAmount *= 2;

                    DamagePopUp.Create(hit.point, damageAmount, isCriticalHit);
                    enemyScript.SetEnemyHealth(health - damageAmount);

                    Debug.Log($"Enemy hit for {damageAmount}, remaining HP: {health - damageAmount}");

                    // 🧟 Enemy death check
                    if (enemyScript.GetEnemyHealth() <= 0)
                    {
                        GetComponent<LootBag>().InstantiateLoot(hit.collider.transform.position);
                        Destroy(hit.collider.gameObject);
                        enemyDestroyed++;
                        OnEnemyDestroyed?.Invoke();
                        Debug.Log("Enemy Destroyed! Total: " + enemyDestroyed);
                    }
                }
                else
                {
                    Debug.LogWarning("Enemy component missing on hit object.");
                }
            }

            // 🔴 Create tracer up to hit point
            CreateWeaponTracer(e.gunEndPosition, hit.point);
        }
        else
        {
            // 🔴 Create tracer up to aim position if no hit
            CreateWeaponTracer(e.gunEndPosition, e.shootPosition);
        }
    }

    // ⚡ Tracer visual
    private void CreateWeaponTracer(Vector3 fromPosition, Vector3 targetPosition)
    {
        Vector3 dir = (targetPosition - fromPosition).normalized;
        float eulerZ = UtilsClass.GetAngleFromVectorFloat(dir) - 90;
        float distance = Vector3.Distance(fromPosition, targetPosition);

        Vector3 tracerSpawnPosition = fromPosition + dir * distance * 0.5f;

        Material tmpWeaponTracerMaterial = new Material(weaponTracerMaterial);
        tmpWeaponTracerMaterial.SetTextureScale("_MainTex", new Vector2(1f, distance / 264f));

        World_Mesh worldMesh = World_Mesh.Create(
            tracerSpawnPosition,
            eulerZ,
            0.5f,
            distance,
            weaponTracerMaterial,
            null,
            10000
        );

        int frame = 0;
        float framerate = 0.16f;
        float timer = 0.1f;
        worldMesh.SetUVCoords(new World_Mesh.UVCoords(0, 0, 16, 264));

        FunctionUpdater.Create(() =>
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                frame++;
                timer += framerate;

                if (frame >= 4)
                {
                    worldMesh.DestroySelf();
                    return true;
                }
                else
                {
                    worldMesh.SetUVCoords(new World_Mesh.UVCoords(264 * frame, 0, 16, 264));
                }
            }
            return false;
        });
    }

    public int GetEnemyDestroyed()
    {
        return enemyDestroyed;
    }
}
