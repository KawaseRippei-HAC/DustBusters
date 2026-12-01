using Unity.VisualScripting;
using UnityEngine;

// ステージクリアした時の演出を管理するクラス
public class StageClearPerformanceManager : MonoBehaviour
{

    // ステージクリア時の演出
    [SerializeField]
    private GameObject stageClearSprite;

    // 演出の時間
    [SerializeField]
    private float effectDuration = 3.0f;

    // 残りの演出の経過時間
    private float effectTimer = 0;

    // 演出が終わったかどうかのフラグ
    [SerializeField]
    private bool isEffectEnd = false;



    // 読み取り用
    public GameObject StageClearSprite => stageClearSprite;

    public bool IsEffectEnd => isEffectEnd;


    // 演出が開始した時に１回だけ呼ばれる処理
    // ここでパーティクルの生成処理とか実装する
    public void OnEffectStart()
    {
        SoundManager.PlaySE(SoundManager.SEList.Clear);

        // ここにパーティクル生成処理とか入れるといいかも
    }

    // 演出中の処理
    private void OnEffectUpdate()
    {
        // UIの更新とか　エフェクトの再生とか
    }

    // 演出終了時の処理
    private void OnEffectEnd()
    {
        // パーティクルの停止とか　UIの非表示とか

        // ステージクリア演出のUIを非表示
        StageClearSprite.SetActive(false);

    }


    // Update is called once per frame
    void Update()
    {
        if (isEffectEnd) return;

        // ステージクリアステートじゃないならreturn
        if (GameStateManager.instance.GameState != GameState.StageClear) return;

        // 演出中の処理
        OnEffectUpdate();

        // タイマー更新
        effectTimer -= Time.deltaTime;
        
        // 演出時間が終わったら
        if (effectTimer <= 0)
        {
            isEffectEnd = true;

            // 演出終了処理
            OnEffectEnd();
        }
    }

    // // エフェクトタイマーなどリセットする
    public void StartEffect()
    {
        // ステージクリア演出のUIを表示
        StageClearSprite.SetActive(true);

        // エフェクトタイマーなどリセットする
        effectTimer = effectDuration;
        isEffectEnd = false;

        // 演出開始時に１回だけ行う処理
        OnEffectStart();
    }



}
