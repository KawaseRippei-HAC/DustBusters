using Unity.VisualScripting;
using UnityEngine;

// ステージ全体の管理や現在のステージ情報を取得するためのクラス
public class StageManager : MonoBehaviour
{
    // ステージ情報の配列
    public StageData[] stages;

    // 現在のステージ番号
    private int currentStageIndex = 0;

    // 仮のステージプリミティブ図形
    // 仮実装で現在はStageの半径などをもとにSpriteRendererで見せるようにする
    public SpriteRenderer stageRenderer;

    // 現在のステージを取得する
    private StageData CurrentStage => stages[currentStageIndex];

    // 現在のステージの半径を取得する
    public float CurrentStageRadius => CurrentStage.StageRadius;

    // 現在のステージの中心位置を取得する
    public Vector3 CurrentStageCenter => CurrentStage.StageCenter;

    // 現在のステージの敵の種類データを取得する
    public EnemySpawnData[] CurrentStageEnemySpawnData => CurrentStage.EnemySpawnData;

    // 現在のステージのインデックスを取得する
    public int CurrentStageIndex => currentStageIndex;

    // ステージの最後かどうか
    public bool HasLastStage()
    {
        // 今のステージ番号が最大ステージの長さを超えていたら
        if (currentStageIndex >= stages.Length - 1)
        {
            return true;
        }
        return false;
    }


    void Start()
    {
        // ステージ番号を０から始める
        currentStageIndex = 0;


        // 中心位置を変更
        stageRenderer.transform.position = CurrentStage.StageCenter;

        // 半径から直径を計算してサイズを変更
        //stageRenderer.transform.localScale =
        //    Vector3.one * (CurrentStage.StageRadius * 2.0f);
    }

    void Update()
    {
        
    }

    // 次のステージに移行する
    public void NextStage()
    {
        Debug.Log("次のステージに移行" + currentStageIndex);
        currentStageIndex++;
    }

    // ステージを指定したステージ番号へ移行する
    public void ChangeStage(int stageIndex)
    {
        Debug.Log("指定した番号のステージに移行" + currentStageIndex);
        currentStageIndex = stageIndex;

    }


}
