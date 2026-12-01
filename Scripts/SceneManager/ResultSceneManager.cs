using UnityEngine;
using UnityEngine.SceneManagement;
public class ResultSceneManager : MonoBehaviour
{
    public void OnTitleButtonClick()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
