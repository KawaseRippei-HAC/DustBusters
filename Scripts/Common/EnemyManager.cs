using UnityEngine;

// 敵の生成や生存数などを管理するクラス
public class EnemyManager : MonoBehaviour
{
    // ステージマネージャーの参照
    [SerializeField]
    private StageManager stageManager;

    // ステージクリア時の演出マネージャーの参照
    [SerializeField]
    private StageClearPerformanceManager stageClearManager;

    // 敵の生存数
    private int enemyCount;

    // 敵を倒した時のスコア累計
    private int scoreSum;

    // 敵の倒したスコアの累計読み取り
    public int ScoreSum => scoreSum;

    // 現在の敵の生存数の読み取り
    public int EnemyCount => enemyCount;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 最初のステージ情報をもとに敵を生成する
        SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("Score" + scoreSum);


        switch(GameStateManager.instance.GameState)
        {
            case GameState.StageClear:

                // ステージクリア演出が終わったら
                if (stageClearManager.IsEffectEnd)
                {                   
                    // 終わったときにゲームステートに遷移させる
                    GameStateManager.instance.ChangeState(GameState.Game);

                    // そのステージの情報をもとに敵を生成する
                    SpawnEnemy();
                }
                break;

            case GameState.Game:
                // もし敵の数が０になったかつ、最後のステージじゃないなら次のステージに遷移        
                if (enemyCount <= 0 && !stageManager.HasLastStage())
                {
                    // 次のステージに移行する
                    stageManager.NextStage();

                    stageClearManager.StartEffect();

                    // ステージクリアステートに遷移して演出を開始する
                    GameStateManager.instance.ChangeState(GameState.StageClear);
                }
                else if (enemyCount <= 0 && stageManager.HasLastStage())
                {

                    // いったんゲームループ成立のために最後のステージで敵を全部倒したら終了させる
                    GameStateManager.instance.ChangeState(GameState.Clear);
                }

                    break;

            default:
                break;

        }

        
    }

    // 敵を生成する処理
    public void SpawnEnemy()
    {
        // ステージ情報を取得
        float radius = stageManager.CurrentStageRadius;
        Vector3 center = stageManager.CurrentStageCenter;

        // ステージの敵生成情報を取得
        EnemySpawnData[] spawnData = stageManager.CurrentStageEnemySpawnData;

        // 敵の種類ごとに生成する
        // spawnData配列から一つ取り出してdataという変数として扱う
        foreach (EnemySpawnData data in spawnData)
        {
            // 敵の種類ごとのスポーンカウントずつ生成する
            for (int i = 0; i < data.spawnCount; i++)
            {
                // ランダムな生成位置
                Vector2 randomPosition =
                    Random.insideUnitCircle * radius;

                Vector3 spawnPosition = center +
                    new Vector3(randomPosition.x, randomPosition.y, 0);

                // 敵を生成
                Enemy enemy = Instantiate(
                    data.enemyPrefab,
                    spawnPosition,
                    Quaternion.identity
                ).GetComponent<Enemy>();

                // Enemyを初期化
                enemy.Initialize(center, radius, this);

                // 生存数を加算
                enemyCount++;
            }
        }
    }

    // 敵が死んだら通知してくる処理
    public void OnEnemyDestroyed(Enemy enemy)
    {
        // 敵の生存数を減らす
        enemyCount--;



        // Enemy側でスコアの変数を読み取ってそれを足していけばスコア計算完了
        scoreSum += enemy.Score;

    }


}
