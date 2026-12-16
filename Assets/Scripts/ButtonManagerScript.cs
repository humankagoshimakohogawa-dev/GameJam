using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManagerScript : MonoBehaviour
{
   public void ToRule()
    {
        // 効果音再生
        SoundManager.instance.PlaySE(SoundManager.instance.ClickButton);

        SceneManager.LoadScene("RuleScene");
        Debug.Log("ルール説明へ");
    }
    public void StartGame()
    {
        SoundManager.instance.PlaySE(SoundManager.instance.ClickButton);

        SceneManager.LoadScene("GameScene");
        Debug.Log("スタートゲーム");
    }
    public void ToTitle()
    {
        SoundManager.instance.PlaySE(SoundManager.instance.ClickButton);

        SceneManager.LoadScene("TitleScene");
        Debug.Log("タイトルへ戻る");
    }
}
