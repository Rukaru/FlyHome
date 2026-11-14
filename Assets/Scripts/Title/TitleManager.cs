using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Fade _fade;

    public void StartGame()
    {
        _fade.FadeIn();
        StartCoroutine(LoadSceneWait());
    }

    private IEnumerator LoadSceneWait()
    {
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene("SelectScene");
    }
}
