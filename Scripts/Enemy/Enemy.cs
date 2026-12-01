
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Random Walk")]
    [SerializeField] private float force = 2f;
    [SerializeField] private float changeInterval = 1f;

    [Header("Resistance")]
    [SerializeField] private float denyableDistance = 2f;
    [SerializeField] private float deathDistance = 5f;
    [SerializeField] private Vector3 center = Vector3.zero;
    [SerializeField] private float regist = 2f;
    [SerializeField] private float maxResistForce = 5f;

    [Header("Fall")]
    [SerializeField] private float fallDistance = 2f;
    [SerializeField] private float fallSpeed = 4f;
    [SerializeField] private float dissolveDuration = 1f;

    private Rigidbody2D rb;
    [Header("Shadeing")]
    [SerializeField] SpriteRenderer spriteRenderer;

    [Header("Components")]
    [SerializeField] private ProjectileSpawner projectileSpawner;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fallSound;
    [SerializeField] private AudioClip dissolveSound;

    private bool destroytag = false;

    private Vector2 direction;
    private float timer;

    private bool alive = true;
    private bool falling = false;

    private Vector2 fallStart;
    private Vector2 fallDirection;
    private float fallProgress;

    private MaterialPropertyBlock propertyBlock;

    private EnemyManager enemyManager;

    private static readonly int DissolveID =
        Shader.PropertyToID("_DissolveAmount");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        propertyBlock = new MaterialPropertyBlock();

        direction = Random.insideUnitCircle.normalized;

        if (projectileSpawner == null)
        {
            projectileSpawner = GetComponent<ProjectileSpawner>();
        }
    }

    private void FixedUpdate()
    {
        if (!alive) return;

        CheckDeath();

        if (!alive) return;

        UpdateRandomWalk();
        ApplyResistance();
    }

    private void Update()
    {
        if (falling)
        {
            UpdateFall();
        }
    }

    private void CheckDeath()
    {
        if (center == null) return;

        float distance = Vector2.Distance(
            rb.position,
            center
        );

        if (distance >= deathDistance)
        {
            StartFall();
        }
    }

    private void StartFall()
    {
        alive = false;
        falling = true;
        destroytag = true;
        // 落下開始音
        if (audioSource != null && fallSound != null)
        {
            audioSource.PlayOneShot(fallSound);
        }

        //↓ここに死亡通知処理を入れる
        if (enemyManager != null)
        {
            enemyManager.OnEnemyDestroyed(this);
        }
        //↑ここに死亡通知

        // 発射機構を停止
        if (projectileSpawner != null)
        {
            projectileSpawner.Stop();
        }

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        fallStart = transform.position;

        fallDirection =
            ((Vector2)transform.position -
             (Vector2)center).normalized;

        if (fallDirection.sqrMagnitude < 0.001f)
            fallDirection = Vector2.right;

        fallProgress = 0f;
    }

    private void UpdateFall()
    {
        float distancePerFrame = fallSpeed * Time.deltaTime;

        fallProgress += distancePerFrame;

        Vector2 position =
            fallStart + fallDirection *
            Mathf.Min(fallProgress, fallDistance);

        transform.position = position;

        if (fallProgress >= fallDistance)
        {
            falling = false;
            StartDissolve();
        }
    }

    private void StartDissolve()
    {
        StartCoroutine(DissolveCoroutine());
    }

    private System.Collections.IEnumerator DissolveCoroutine()
    {
        // 消滅開始音
        if (audioSource != null && dissolveSound != null)
        {
            audioSource.PlayOneShot(dissolveSound);
        }

        ShowScore();
        float elapsed = 0f;

        while (elapsed < dissolveDuration)
        {
            elapsed += Time.deltaTime;

            float amount = Mathf.Clamp01(
                elapsed / dissolveDuration
            );

            spriteRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(DissolveID, amount);
            spriteRenderer.SetPropertyBlock(propertyBlock);

            yield return null;
        }

       
        Destroy(gameObject);
    }

    private void UpdateRandomWalk()
    {
        timer += Time.fixedDeltaTime;

        if (timer >= changeInterval)
        {
            timer = 0f;

            float angle = Random.Range(-45f, 45f);
            direction = Quaternion.Euler(0f, 0f, angle)
                * direction;
        }

        rb.AddForce(direction * force);
    }

    private void ApplyResistance()
    {
        if (center == null) return;

        Vector2 offset =
            rb.position - (Vector2)center;

        float distance = offset.magnitude;

        if (distance < denyableDistance) return;

        float resistance = Mathf.Min(
            distance * regist,
            maxResistForce
        );

        rb.AddForce(
            -offset.normalized * resistance,
            ForceMode2D.Force
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (center == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            center,
            denyableDistance
        );

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            center,
            deathDistance
        );
    }

    public void Initialize(Vector3 _center,float stageRadius,EnemyManager _enemyManager)
    {
        // 敵の死ぬ距離
        deathDistance = stageRadius;

        // ステージの中心位置
        center = _center;

        // EnemyにEnemyManagerをセットする
        enemyManager = _enemyManager;
    }

    public void InstantDestroy()
    {
        if (!destroytag
            )
        {
            if (enemyManager != null)
            {
                enemyManager.OnEnemyDestroyed(this);
            }
        }
        Destroy(gameObject);

    }




    [Header("Score")]
    [SerializeField] private int score = 100;
    [SerializeField] private GameObject scorePopupPrefab;


    public int Score => score;
    private void ShowScore()
    {
        if (scorePopupPrefab == null) return;

        GameObject popup = Instantiate(
            scorePopupPrefab,
            transform.position,
            Quaternion.identity
        );

        popup.GetComponent<ScorePopup>()?.Initialize(score);
    }
}
