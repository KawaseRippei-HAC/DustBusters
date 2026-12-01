using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class player : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float move_speed = 10.0f;

    private Camera mainCamera;

    [Header("ノックバック設定")]
    // ノックバック倍率
    [SerializeField] private float knock_back_multiplier = 2.0f;

    // 最小ノックバック力
    [SerializeField] private float min_knockback_force = 3.0f;

    // 最大ノックバック力
    [SerializeField] private float max_knockback_force = 20.0f;

    [Header("回転設定")]
    [SerializeField] private float rotation_speed = 15.0f;

    [Header("キラキラエフェクト")]
    [SerializeField] private ParticleSystem sparkle_effect;

    // キラキラが発生し始める速度
    [SerializeField] private float sparkle_min_speed = 10.0f;

    // キラキラが最大量になる速度
    [SerializeField] private float sparkle_max_speed = 1500.0f;

    // 最小発生量
    [SerializeField] private float min_emission_rate = 5.0f;

    // 最大発生量
    [SerializeField] private float max_emission_rate = 40.0f;

    // キラキラの発生量
    [SerializeField] private float sparkle_emission_rate = 30.0f;

    // キラキラの最小サイズ
    [SerializeField] private float sparkle_min_size = 0.05f;

    // キラキラの最大サイズ
    [SerializeField] private float sparkle_max_size = 0.15f;

    [Header("スプライト設定")]
    [SerializeField] private SpriteRenderer sprite_renderer;

    // 通常時のスプライト
    [SerializeField] private Sprite normal_sprite;

    // 左クリック中のスプライト
    [SerializeField] private Sprite attack_sprite;

    // マウスの前回位置
    private Vector2 prev_mouse_pos;

    // マウスの移動方向
    private Vector2 move_direction;

    // マウスの移動速度
    private float current_move_speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // メインカメラを取得
        mainCamera = Camera.main;

        // 初期マウス位置を保存
        if (Mouse.current != null)
        {
            prev_mouse_pos = Mouse.current.position.ReadValue();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // マウス位置を取得して移動
        MoveToMousePosition();

        // マウス移動方向に回転
        RotateToMouseDirection();

        // キラキラエフェクトを制御
        UpdateSparkleEffect();

        // スプライトの切り替え
        UpdateSprite();
    }

    // マウス位置移動
    private void MoveToMousePosition()
    {
        // マウスが接続されているか確認
        if (Mouse.current == null) return;

        // マウスのスクリーン座標を取得
        Vector2 mouse_pos = Mouse.current.position.ReadValue();

        // マウスの移動量を取得
        Vector2 mouse_movement = mouse_pos - prev_mouse_pos;

        // 移動方向を更新
        if (mouse_movement.sqrMagnitude > 0.0001f)
        {
            move_direction = mouse_movement.normalized;
        }

        // マウスの移動速度を取得
        current_move_speed = mouse_movement.magnitude / Time.deltaTime;

        // スクリーン座標をワールド座標に変換
        Vector3 target_pos = mainCamera.ScreenToWorldPoint(mouse_pos);

        // Z座標固定
        target_pos.z = transform.position.z;

        // Playerをマウス位置に直接移動
        transform.position = target_pos;

        // 現在位置を次回用に保存
        prev_mouse_pos = mouse_pos;
    }

    // 敵との接触を検知
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 左クリックを押していなければ何もしない
        if (!Mouse.current.leftButton.isPressed) return;

        // Rigidbodyを取得
        Rigidbody2D enemy = other.GetComponent<Rigidbody2D>();

        // 敵が存在しないとき何もしない
        if (enemy == null) return;

        // マウスの移動速度からノックバック力を計算
        float knockback_force = Mathf.Clamp(
            current_move_speed * knock_back_multiplier / 100.0f,
            min_knockback_force,
            max_knockback_force
            );

        Debug.Log(current_move_speed);
        Debug.Log(knockback_force);

        Debug.Log("敵と接触している");

        enemy.AddForce(move_direction * knockback_force, ForceMode2D.Impulse);
    }

    // マウスの移動方向にほうきを向ける
    private void RotateToMouseDirection()
    {
        if (move_direction.sqrMagnitude < 0.0001f) return;

        // 移動方向から角度を取得
        float angle = Mathf.Atan2(
            move_direction.y,
            move_direction.x) * Mathf.Rad2Deg;

        // -X方向が正面なので180度補正
        angle += 180.0f;

        // 目標回転を作成
        Quaternion target_rotation = Quaternion.Euler(
            0.0f,
            0.0f,
            angle
            );

        // Playerを回転
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target_rotation,
            rotation_speed * Time.deltaTime
            );
    }

    // キラキラエフェクトの制御
    private void UpdateSparkleEffect()
    {
        if (sparkle_effect == null || Mouse.current == null) return;

        // 左クリックが押されているか確認
        bool is_attacking = Mouse.current.leftButton.isPressed;

        // 移動しているか確認
        bool is_moving = current_move_speed >= sparkle_min_speed;

        // Emissionモジュールを取得
        ParticleSystem.EmissionModule emission =
            sparkle_effect.emission;

        // 移動中かつ左クリックを押していなければ発生停止
        emission.enabled = is_moving && is_attacking;

        if (!is_moving && !is_attacking) return;

        // 発生量を設定
        emission.rateOverTime = sparkle_emission_rate;

        // 移動速度を0～1に変換
        float speed_rate = Mathf.InverseLerp(
            sparkle_min_speed,
            sparkle_max_speed,
            current_move_speed
            );

        // 移動速度に応じて発生量を変更
        float emission_rate = Mathf.Lerp(
            min_emission_rate,
            max_emission_rate,
            speed_rate
            );

        emission.rateOverTime = emission_rate;

        // mainモジュール取得
        ParticleSystem.MainModule main = sparkle_effect.main;

        // 移動速度に応じて粒子サイズを変更
        float sparkle_size = Mathf.Lerp(
            sparkle_min_size,
            sparkle_max_size,
            speed_rate
            );

        main.startSize = sparkle_size;
    }

    // マウスのクリック状態に応じてスプライトを切り替える
    private void UpdateSprite()
    {
        if (Mouse.current == null) return;

        if (sprite_renderer == null) return;

        // 左クリックの状態を取得
        bool is_attacking = Mouse.current.leftButton.isPressed;

        // スプライトを切り替える
        if (is_attacking)
        {
            sprite_renderer.sprite = attack_sprite;
        }
        else
        {
            sprite_renderer.sprite = normal_sprite;
        }

    }
}
