
using System.Collections;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform spawnPoint;

    [Header("Settings")]
    [SerializeField] private float interval = 3f;

    [SerializeField, Range(0f, 1f)]
    private float probability = 0.3f;

    [SerializeField] private float projectileSpeed = 5f;

    [Header("Warning")]
    [SerializeField] private SpriteRenderer warningRenderer;
    [SerializeField] private Color warningColor = Color.red;
    [SerializeField] private float warningDuration = 1f;
    [SerializeField] private float blinkInterval = 0.15f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private float timer;
    private bool active = true;
    private bool warning = false;

    private Coroutine warningCoroutine;

    private void Awake()
    {
        if (warningRenderer == null)
            warningRenderer = GetComponent<SpriteRenderer>();

        if (warningRenderer != null)
            originalColor = warningRenderer.color;
    }

    private void Update()
    {
        if (!active || warning) return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            TryShoot();
        }
    }

    private void TryShoot()
    {
        if (Random.value < probability)
        {
            warningCoroutine = StartCoroutine(WarningRoutine());
        }
    }

    private IEnumerator WarningRoutine()
    {
        warning = true;

        float elapsed = 0f;
        bool red = false;

        while (elapsed < warningDuration)
        {
            red = !red;

            warningRenderer.color =
                red ? warningColor : originalColor;

            yield return new WaitForSeconds(blinkInterval);

            elapsed += blinkInterval;
        }

        warningRenderer.color = originalColor;

        warning = false;
        warningCoroutine = null;

        if (active)
            Shoot();
    }

    private void Shoot()
    {
        if (projectilePrefab == null) return;

        Vector2 direction =
            Random.insideUnitCircle.normalized;

        Vector3 position = spawnPoint != null
            ? spawnPoint.position
            : transform.position;

        GameObject obj = Instantiate(
            projectilePrefab,
            position,
            Quaternion.identity
        );

        Projectile projectile = obj.GetComponent<Projectile>();

        if (projectile != null)
            projectile.Launch(direction, projectileSpeed);
    }

    public void Stop()
    {
        active = false;

        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
            warningCoroutine = null;
        }

        warning = false;

        if (warningRenderer != null)
            warningRenderer.color = originalColor;
    }

    public void StartShooting()
    {
        active = true;
        timer = 0f;
    }
}
