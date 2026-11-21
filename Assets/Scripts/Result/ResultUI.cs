using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _distanceText;
    [SerializeField] private TMP_Text _resultText;
    [SerializeField] private TMP_Text _commentText;
    private FadeManager _fadeManager;

    public void RestartGame()
    {
        AudioManager.Instance.ButtonSE();
        FadeManager.NextSceneName = "Main";
        _fadeManager.StartFade();
    }

    public void BackToMenu()
    {
        AudioManager.Instance.ButtonSE();

        FadeManager.NextSceneName = "Title";
        _fadeManager.StartFade();
        FadeManager.NextSceneName = "SelectScene";
    }

    void Start()
    {
        _fadeManager = FadeManager.Instance;
        int distance = Mathf.CeilToInt(GameResultData.RemainingDistance);
        _distanceText.text = $"家までの距離は：{distance}m";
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
