using UnityEngine;
using TMPro;

public class ResultManagerF : MonoBehaviour
{
    [Header("時間表示用テキスト")]
    // 今回のクリアタイム表示用
    [SerializeField] private TMP_Text time_Text;

    // ベストタイム表示用
    [SerializeField] private TMP_Text[] best_time_Text;


    float time = 0.0f;

    float[] best_time = { 0, 0, 0, 0 };

    //=======================================
    void Start()
    {
        OnTimeText();
    }

    //=======================================
    void Update()
    {
        
    }

    //=======================================
    private void OnTimeText()
    {
        // 今回のクリアタイムを呼び出す、保存されていなければダミーデータ5940を呼び出す
        time = PlayerPrefs.GetFloat("TIME", 5940);

        // クリアタイム表示
        int min = Mathf.FloorToInt(time / 60f);
        int sec = Mathf.FloorToInt(time % 60f);
        time_Text.text = $"TIME {min:00}:{sec:00}";

        //-----------------------------------
        // ベストタイム更新

        // ベストタイムを3位分呼び出す
        best_time[1] = PlayerPrefs.GetFloat("BEST_TIME1", 5940);
        best_time[2] = PlayerPrefs.GetFloat("BEST_TIME2", 5940);
        best_time[3] = PlayerPrefs.GetFloat("BEST_TIME3", 5940);

        // 1位のクリアタイムより今回のクリアタイムが短かったらランキング更新
        if (time < best_time[1])
        {
            // 1位のデータを今回のタイムに
            PlayerPrefs.SetFloat("BEST_TIME1", time);
            // 1位のデータを2位に格下げ
            PlayerPrefs.SetFloat("BEST_TIME2", best_time[1]);
            // 2位のデータを3位に格下げ
            PlayerPrefs.SetFloat("BEST_TIME3", best_time[2]);

            PlayerPrefs.Save();

            // 再度ベストタイムを呼び出し
            best_time[1] = PlayerPrefs.GetFloat("BEST_TIME1", 5940);
            best_time[2] = PlayerPrefs.GetFloat("BEST_TIME2", 5940);
            best_time[3] = PlayerPrefs.GetFloat("BEST_TIME3", 5940);
        }

        //-----------------------------------
        // ベストタイム表示
        float[] best_min = { 0, 0, 0, 0 };
        float[] best_sec = { 0, 0, 0, 0 };

        for (int i = 1; i <= 3; ++i)
        {
            best_min[i] = Mathf.FloorToInt(best_time[i] / 60f);
            best_sec[i] = Mathf.FloorToInt(best_time[i] % 60f);
            best_time_Text[i].text = $"BEST_TIME {best_min[i]:00}:{best_sec[i]:00}";
        }

    }
}
