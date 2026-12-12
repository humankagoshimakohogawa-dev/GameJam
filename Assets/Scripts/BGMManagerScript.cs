using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManagerScript : MonoBehaviour
{
    public static BGMManagerScript Instance { get; private set; }

    [Header("BGM")]
    [SerializeField] AudioClip titleBgmClip;
    [SerializeField] AudioClip gameBgmClip;
    [SerializeField] AudioClip resultBgmClip;

    [Header("効果音")]
    [SerializeField] AudioClip clickButtonClip;
    [SerializeField] AudioClip moleClickClip;
    [SerializeField] AudioClip missClip;
    [SerializeField] AudioClip trueClickClip;

    AudioSource titleBgmSource;
    AudioSource gameBgmSource;

    AudioSource resultBgmSource;
    AudioSource clickButtonSource;
    AudioSource clickMoleSource;
    AudioSource missSource;
    AudioSource trueSource;

    public enum SEType
    {
        ClickButton,
        MoleClick,
        Miss,
        TrueClick
    }

    void Awake()
    {
        // シングルトン化（重複防止）
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource[] sources = GetComponents<AudioSource>();

        titleBgmSource = sources.Length > 0 ? sources[0] : gameObject.AddComponent<AudioSource>();
        gameBgmSource = sources.Length > 1 ? sources[1] : gameObject.AddComponent<AudioSource>();
        resultBgmSource = sources.Length > 2 ? sources[2] : gameObject.AddComponent<AudioSource>();
        clickButtonSource = sources.Length > 3 ? sources[3] : gameObject.AddComponent<AudioSource>();
        clickMoleSource = sources.Length > 4 ? sources[4] : gameObject.AddComponent<AudioSource>();
        missSource = sources.Length > 5 ? sources[5] : gameObject.AddComponent<AudioSource>();
        trueSource = sources.Length > 6 ? sources[6] : gameObject.AddComponent<AudioSource>();

        titleBgmSource.loop = true;
        titleBgmSource.spatialBlend = 0f; // 2Dサウンド化

        gameBgmSource.loop = true;
        gameBgmSource.spatialBlend = 0f;

        resultBgmSource.loop = true;
        resultBgmSource.spatialBlend = 0f;

        clickButtonSource.loop = false;
        clickButtonSource.volume = 1.0f;       // 音量100%
        clickButtonSource.spatialBlend = 0f;  // 2Dサウンド化

        clickMoleSource.loop = false;
        clickMoleSource.volume = 1.0f;       // 音量100%
        clickMoleSource.spatialBlend = 0f;  // 2Dサウンド化

        missSource.loop = false;
        missSource.volume = 1.0f;       // 音量100%
        missSource.spatialBlend = 0f;  // 2Dサウンド化

        trueSource.loop = false;
        trueSource.volume = 1.0f;       // 音量100%
        trueSource.spatialBlend = 0f;  // 2Dサウンド化
    }

    void Start()
    {
        CheckAndPlaySceneBGM(SceneManager.GetActiveScene().name);
    }

    void Update()
    {
        CheckAndPlaySceneBGM(SceneManager.GetActiveScene().name);
    }

    private void CheckAndPlaySceneBGM(string sceneName)
    {
        if (sceneName == "TitleScene") PlayTitleBGM();
        else if (sceneName == "GameScene") PlayGameBGM();
        else if (sceneName == "ResultScene") PlayResultBGM();
    }

    public void PlayTitleBGM()
    {
        if (titleBgmClip == null || titleBgmSource.clip == titleBgmClip) return;
        titleBgmSource.clip = titleBgmClip;
        titleBgmSource.Play();
    }

    public void PlayGameBGM()
    {
        if (gameBgmClip == null || gameBgmSource.clip == gameBgmClip) return;
        gameBgmSource.clip = gameBgmClip;
        gameBgmSource.Play();
    }

    public void PlayResultBGM()
    {
        if (resultBgmClip == null || resultBgmSource.clip == resultBgmClip) return;
        resultBgmSource.clip = resultBgmClip;
        resultBgmSource.Play();
    }

    public void PlayClickSound(SEType seType)
    {
        switch (seType)
        {
            case SEType.ClickButton:
                PlayClickButton();
                break;

            case SEType.MoleClick:
                PlayMoleClick();
                break;

            case SEType.Miss:
                PlayMiss();
                break;

            case SEType.TrueClick:
                PlayTrueClick();
                break;
        }
    }

    public void PlayClickButton()
    {
        if (clickButtonClip == null) return;
        clickButtonSource.PlayOneShot(clickButtonClip);
    }

    public void PlayMoleClick()
    {
        if (moleClickClip == null) return;
        clickMoleSource.PlayOneShot(moleClickClip);
    }

    public void PlayMiss()
    {
        if (missClip == null) return;
        missSource.PlayOneShot(missClip);
    }

    public void PlayTrueClick()
    {
        if (trueClickClip == null) return;
        trueSource.PlayOneShot(trueClickClip);
    }

}
