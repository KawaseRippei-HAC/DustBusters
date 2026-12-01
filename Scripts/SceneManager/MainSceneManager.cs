using UnityEngine;
using UnityEngine.SceneManagement;
public class MainSceneManager : MonoBehaviour
{

    public void Start()
    {
        SoundManager.PlayBGM(SoundManager.BGMList.Main);
    }

    public void OnResultButtonClick()
    {
        SoundManager.PlaySE(SoundManager.SEList.Click);

        Time.timeScale = 1.0f;

        SceneManager.LoadScene("TitleScene");
    }
}
