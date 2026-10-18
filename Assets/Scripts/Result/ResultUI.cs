using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _distanceText;
    [SerializeField] private TMP_Text _resultText;
    [SerializeField] private TMP_Text _commentText;
    public void RestartGame()
    {
        SceneManager.LoadScene("Main");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Title");
    }

    void Start()
    {
        int distance = Mathf.CeilToInt(GameResultData.RemainingDistance);
        _distanceText.text = $"飛んで家までの距離は：{distance}m";
        if (GameResultData.HasArrived)
        {
            _resultText.text = "判定：帰宅成功!";
            _commentText.text = "帰ってゲームしよう～"; 
        }
        else
        {
            _resultText.text = "判定：帰れなかった！";
            _commentText.text = "退勤したのに、まだ通勤している。";
        }
    }
}
