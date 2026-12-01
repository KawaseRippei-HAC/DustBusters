
using System.Collections;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("Blink")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color blinkColor = Color.red;
    [SerializeField] private float blinkInterval = 0.2f;
    [SerializeField] private int blinkCount = 6;

    [Header("Explosion")]
    [SerializeField] private float explosionRadius = 4f;
    [SerializeField] private float explosionForce = 10f;
    [SerializeField] private LayerMask targetLayers = ~0;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip explosionSound;

    [SerializeField] private Enemy enemy;

    private Color originalColor;
    private bool exploded = false;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.color = blinkColor;
            yield return new WaitForSeconds(blinkInterval);

            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(blinkInterval);
        }

        Explode();
    }

    private void Explode()
    {
        if (exploded) return;
        exploded = true;

        // 爆発エフェクト
        if (explosionEffect != null)
        {
            Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );
        }

        // 爆発音
        if (explosionSound != null)
        {
            ExplosionSound.Play(
     explosionSound,
     transform.position
 );
        }

        // 周囲のColliderを検索
        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            transform.position,
            explosionRadius,
            targetLayers
        );

        foreach (Collider2D col in colliders)
        {
            Rigidbody2D targetRb = col.attachedRigidbody;

            if (targetRb == null) continue;

            // 爆弾自身は除外
            if (targetRb.gameObject == gameObject) continue;

            Vector2 direction =
                targetRb.worldCenterOfMass -
                (Vector2)transform.position;

            if (direction.sqrMagnitude < 0.001f)
                direction = Random.insideUnitCircle.normalized;

            targetRb.AddForce(
                direction.normalized * explosionForce,
                ForceMode2D.Impulse
            );
        }

        enemy.InstantDestroy();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
