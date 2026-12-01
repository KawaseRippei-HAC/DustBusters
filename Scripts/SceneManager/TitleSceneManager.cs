using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleSceneManeger : MonoBehaviour
{
    [SerializeField]
    private GameObject rulePanel;
    public void Start()
    {
        SoundManager.PlayBGM(SoundManager.BGMList.Main);
        OnRuleCloseButtonClick();
    }

    public void OnStartButtonClick()
    {
        SoundManager.PlaySE(SoundManager.SEList.Click);
        SceneManager.LoadScene("MainScene");
    }
    publicÅ@void OnRuleOpenButtonClick()
    {
        rulePanel.SetActive(true);
    }
    public void OnRuleCloseButtonClick()
    {
        rulePanel.SetActive(false);
    }
    public void OnQuitButoonClick()
    {
        SoundManager.PlaySE(SoundManager.SEList.Click);
        Application.Quit();

    }
}
