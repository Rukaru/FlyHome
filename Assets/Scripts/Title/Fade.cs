using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Fade : MonoBehaviour
{
    [SerializeField] private float _fadeSpeed = 0.02f; // フェード速度
    [SerializeField] private Image _fadeImage;
    private float alpha;

    void Start()
    {
        alpha = _fadeImage.color.a;
    }

    public void FadeIn()
    {
        StartCoroutine(FadeEffect(1)); // フェードイン
    }

    public void FadeOut()
    {
        StartCoroutine(FadeEffect(0)); // フェードアウト
    }

    private IEnumerator FadeEffect(float targetAlpha)
    {
        while (!Mathf.Approximately(alpha, targetAlpha))
        {
            alpha = Mathf.MoveTowards(alpha, targetAlpha, _fadeSpeed);
            _fadeImage.color = new Color(_fadeImage.color.r, _fadeImage.color.g, _fadeImage.color.b, alpha);
            yield return null;
        }
    }
}
