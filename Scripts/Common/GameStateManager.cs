using Unity.VisualScripting;
using UnityEngine;

// ゲーム状態の構造体
public enum GameState
{
    Game = 0,
    Pause,
    Clear,
    StageClear
}

// ゲーム状態を管理するクラス
// ポーズ管理とかもここで一括で管理する
public class GameStateManager : MonoBehaviour
{
    // シングルトンで記述、ほかのファイルでも使えるようにするため
    public static GameStateManager instance;

    // ゲームの状態管理
    private GameState gameState = GameState.Game;

    // 他のスクリプトの参照からGameStateで現在のゲーム状態を取得できる
    public GameState GameState => gameState;

    // シングルトンの中身を入れる
    void Awake()
    {
        if(!instance)
        {
            instance = this;
            Debug.Log("GameStateManagerのシングルトンをセット完了");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
        // 最初はいったんGame状態からスタートする
        gameState = GameState.Game;
        Debug.Log(gameState);
    }

    // Update is called once per frame
    void Update()
    {
        if(gameState == GameState.Game || gameState == GameState.StageClear)
        {
            Cursor.visible = false;
        }
        else
        {
            Cursor.visible = true;
        }


            switch (gameState)
            {
                case GameState.Game:
                Time.timeScale = 1.0f;                    

                    break;
                case GameState.Clear:
                Time.timeScale = 0.0f;
                    break;

            default:
                break;

            }
    }

    // 指定したゲームステートに変更する
    public void ChangeState(GameState state)
    {
        gameState = state;
        Debug.Log(state);
    }

   


}
