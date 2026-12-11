using TMPro;
using UnityEngine;

public class GameTimerPAKURI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
 
    [Header("時間表示")]
    [SerializeField]
    private TMP_Text timeText;

    public float elapsedTime = 0f;

    [Header("ゲームマネージャー")]
    [SerializeField]
    private GameManagerFScript gameManager;

    //=======================================
    private void Start()
    {

        elapsedTime = 0f;

        UpdateTimeText();
    }

    // Update is called once per frame
   
    //=======================================
    private void Update()
    {
        if (!gameManager.isGameCleare)
        {
            elapsedTime += Time.deltaTime;
        }

        UpdateTimeText();
    }

    //=======================================
    private void UpdateTimeText()
    {
        if (timeText == null)
        {
            return;
        }

        // 経過時間から分と秒を算出してテキストとして表示
        int min = Mathf.FloorToInt(elapsedTime / 60f);
        int sec = Mathf.FloorToInt(elapsedTime % 60f);

        timeText.text = $"Time {min:00}:{sec:00}";

        //timeText.text = "経過時間 : " + elapsedTime.ToString("F2");
    }
}