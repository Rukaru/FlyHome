using UnityEngine;

using UnityEngine.SceneManagement;

using System.Collections;

using UnityEngine.UI;

public class FadeManager : MonoBehaviour

{

    [SerializeField] private float _fadeSpeed = 0.005f; // フェード速度

    [SerializeField] private Image _fadeImage;

    private float alpha;

    [SerializeField] private GameObject _fadeCanvas;

    public static FadeManager Instance;

    public static string NextSceneName;

    private void Awake()

    {

        Instance = this;

        DontDestroyOnLoad(_fadeCanvas);

        DontDestroyOnLoad(gameObject);

    }

    void Start()

    {

        NextSceneName = "SelectScene";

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

    public void StartFade()

    {

        _fadeCanvas.SetActive(true);

        FadeIn();

        StartCoroutine(LoadSceneWait(NextSceneName));

    }

    private IEnumerator LoadSceneWait(string nextSceneName)

    {

        yield return new WaitForSeconds(0.7f);

        SceneManager.LoadScene(nextSceneName);

        FadeOut();

        yield return new WaitForSeconds(0.7f);

        _fadeCanvas.SetActive(false);

    }

}

