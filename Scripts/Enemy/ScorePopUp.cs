using System.Collections;
using TMPro;
using UnityEngine;

public class ScorePopup : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    [Header("Movement")]
    [SerializeField] private float initialSpeed = 4f;
    [SerializeField] private float deceleration = 8f;

    [Header("Lifetime")]
    [SerializeField] private float stayDuration = 0.5f;

    private Vector3 velocity;

    public void Initialize(int score)
    {
        scoreText.text = $"+{score}";
        velocity = Vector3.up * initialSpeed;

        StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        // ã¸EŒ¸‘¬
        while (velocity.sqrMagnitude > 0.001f)
        {
            transform.position += velocity * Time.deltaTime;

            velocity = Vector3.MoveTowards(
                velocity,
                Vector3.zero,
                deceleration * Time.deltaTime
            );

            yield return null;
        }

        // ’âŽ~
        yield return new WaitForSeconds(stayDuration);

        // Canvas‚²‚Æ”jŠü
        Destroy(gameObject);
    }
}