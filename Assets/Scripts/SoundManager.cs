using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    // シングルトン化に使用
    public static SoundManager instance;

    [Header("BGMクリップ用配列")]
    [SerializeField] AudioClip[] bgmClip;

    [Header("BGMクリップが配列の何番目に入っているか")]
    public int Title = 0;
    public int Game = 1;
    public int Result = 2;

    [Header("SEクリップ用配列")]
    [SerializeField] AudioClip[] seClip;

    [Header("SEクリップが配列の何番目に入っているか")]
    public int ClickButton = 0;
    public int MoleClick = 1;
    public int Miss = 2;
    public int TrueClick = 3;

    AudioSource bgmSource;
    AudioSource seSource;

    private string activeScene;

    //=============================================================================================
    private void Awake()
    {
        // シングルトン化
        // すでにinstanceに何か入っていたら削除してリターン
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        // instanceに自身を入れる
        instance = this;

        //-----------------------------------------------------------------------------------------
        // シーンが変わってもこのオブジェクトは破棄しない
        DontDestroyOnLoad(this.gameObject);

        //-----------------------------------------------------------------------------------------
        // 自身が持っているオーディオソースを取得, 配列にして複数取得できるように
        AudioSource[] sources = GetComponents<AudioSource>();

        // オーディオソースを1つ以上取得できているなら、最初に取得したソースをBGM用に使用
        // 1つも取得できていなければ新たにソースを追加して使用
        bgmSource = sources.Length > 0 ? sources[0] : gameObject.AddComponent<AudioSource>();
        // セットされたBGMを再生するとき、ループ再生するように設定
        bgmSource.loop = true;

        // オーディオソースを2つ以上取得できているなら、次に取得したソースをSE用に使用
        // 2つ以上取得できていなければ新たにソースを追加して使用
        seSource = sources.Length > 0 ? sources[0] : gameObject.AddComponent<AudioSource>();

        //-----------------------------------------------------------------------------------------
        // 現在のシーン名を取得し、それに応じたBGMを再生
        activeScene = SceneManager.GetActiveScene().name;
        ChangeBGM();
    }

    //=============================================================================================
    private void Start()
    {

    }

    //=============================================================================================
    private void Update()
    {
        CheckScene();
    }


    //=============================================================================================
    //=============================================================================================
    public void PlayBGM(int bgmType)
    {
        // クリップが設定されていなければ何もせずリターン
        if (bgmClip[bgmType] == null) { return; }

        // 送られてきた種類に対応したBGMをソースにセット
        bgmSource.clip = bgmClip[bgmType];

        // ソースにセットされたBGMを再生
        bgmSource.Play();
    }

    //=============================================================================================
    public void PlaySE(int seType)
    {
        if (seClip[seType] == null) { return; }

        // ソースにセットされたBGMを再生
        seSource.PlayOneShot(seClip[seType]);
    }

    //=============================================================================================
    // 現在のシーンによって再生するBGMを変更する
    private void ChangeBGM()
    {
        if (activeScene == "ruleScene") { return; }

        switch (activeScene)
        {
            case "TitleScene":
                PlayBGM(Title);
                break;

            case "GameScene":
                PlayBGM(Game);
                break;

            case "ResultScene":
                PlayBGM(Result);
                break;

        }
    }

    //=============================================================================================
    // 現在のシーンを確認
    private void CheckScene()
    {
        // 現在いるシーンの名前を常に取得し、更新し続ける
        activeScene = SceneManager.GetActiveScene().name;

        // 現在のシーンがタイトル以外なら、DontDestroyOnLoadから外す
        // (タイトル → ルール間でのみこのオブジェクトを引き継ぐ)
        if (activeScene != "TitleScene")
        { SceneManager.MoveGameObjectToScene(this.gameObject, SceneManager.GetActiveScene()); }
    }

}
