using UnityEngine;
using UnityEngine.Rendering;

public class SoundManager : MonoBehaviour
{
    public enum BGMList
    {
        Main
    }
    public enum SEList
    {
        Button,
        Click,
        Clear
    }

    private static SoundManager Instance;

    [Header("AudioSource")]
    [SerializeField]
    private AudioSource BGMAudioSourse;
    [SerializeField]
    private AudioSource[] SEAudioSourse;
    [Header("BGM")]
    [SerializeField]
    private BGMData[] BGMSoumds;
    [Header("SE")]
    [SerializeField]
    private SEData[] SESounds;
    [System.Serializable]
    public class BGMData
    {
        public BGMList sound;
        public AudioClip clip;
    }

    [System.Serializable]
    public class SEData
    {
        public SEList sound;
        public AudioClip clip;
    }
    public int currentSEIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public static void PlayBGM(BGMList sound)
    {
        int index = (int)sound;
        Instance.BGMAudioSourse.clip = Instance.BGMSoumds[index].clip;
        Instance.BGMAudioSourse.Play();
    }
    public static void PlaySE(SEList sound)
    {
        int index = (int)sound;

        Instance.SEAudioSourse[Instance.currentSEIndex].PlayOneShot(Instance.SESounds[index].clip);
        Instance.currentSEIndex =(Instance.currentSEIndex + 1) % Instance.SEAudioSourse.Length;
    }
}

