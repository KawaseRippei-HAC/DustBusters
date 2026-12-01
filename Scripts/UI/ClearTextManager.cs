using TMPro;
using UnityEngine;

public class ClearTextManager : MonoBehaviour
{
    [SerializeField]
    private StageManager stageManager;
    [SerializeField]
    TextMeshProUGUI stageText;
    // Update is called once per frame
    void Update()
    {
        stageText.text = stageManager.CurrentStageIndex.ToString()+"ステージ目クリア";
    }
}
