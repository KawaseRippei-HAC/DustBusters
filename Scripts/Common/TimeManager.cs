using UnityEngine;

// ゲーム中の制限時間を管理するクラス
public class TimeManager : MonoBehaviour
{

    // 制限時間
    [SerializeField]
    private float timeLimit = 60.0f;

    // 残り時間
    private float remainingTime;



    // 残り時間を取得
    public float RemainingTime => remainingTime;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        remainingTime = timeLimit;
    }

    // 制限時間を計測して０になったらClearステートに移行する
    void Update()
    {
        if (!GameStateManager.instance) Debug.Log("GameStateManagerのインスタンスがない");

        // ゲーム中以外はカウントしない
        if (GameStateManager.instance.GameState != GameState.Game)
        {
            return;
        }

        // 時間を減らす
        remainingTime -= Time.deltaTime;

        // 時間切れ判定
        if (remainingTime <= 0.0f)
        {
            remainingTime = 0.0f;
            OnTimeUp();
        }
    }

    // 時間切れ
    private void OnTimeUp()
    {
        // いったん今はClearステートに移行したら終わり
        GameStateManager.instance.ChangeState(GameState.Clear);
    }

}
