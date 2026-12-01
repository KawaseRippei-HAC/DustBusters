using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainSceneUIManager : MonoBehaviour
{
    public static GameStateManager instance;

    private GameState gameState;
    //リザルトパネル
    [SerializeField]
    private GameObject resultPanel;
    //タイムテキスト　エネミー数のテキスト
    [SerializeField]
    private TimeManager timeManager;
    [SerializeField]
    private EnemyManager enemyManager;
    [SerializeField]
    private StageManager stageManager;
    [SerializeField]
    TextMeshProUGUI timeText;
    [SerializeField]
    TextMeshProUGUI enemyCountText;
    [SerializeField]
    TextMeshProUGUI stageCountText;
    [SerializeField]
    TextMeshProUGUI enemyScoreText;

    // Update is called once per frame
    public void Start()
    {
        resultPanel.SetActive(false);
    }



    public void Update()
    {

        timeText.text = ((int)timeManager.RemainingTime).ToString();
        enemyCountText.text = "×" + enemyManager.EnemyCount.ToString();
        stageCountText.text = stageManager.CurrentStageIndex.ToString();
        enemyScoreText.text = enemyManager.ScoreSum.ToString();
        if (GameStateManager.instance.GameState == GameState.Clear)
        {
            resultPanel.SetActive(true);
        }
        
    }

}
