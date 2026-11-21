using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.VisualScripting;

public class SelectManager : MonoBehaviour
{
    [SerializeField] private Fade _fade;
    [SerializeField] private GameObject _fadePanel;
    [SerializeField] private GameObject[] _selectImage;
    public static int index = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        index = 0;
        _fade.FadeOut();
        StartCoroutine(PanelOff());
    }

    public void SelectLeft()
    {
        _selectImage[index].SetActive(false);
        if (index - 1 >= 0)
        {
            index--;
        }
        else index = 2;
        _selectImage[index].SetActive(true);
    }

    public void SelectRight()
    {
        _selectImage[index].SetActive(false);
        if (index + 1 < 3)
        {
            index++;
        }
        else index = 0;
        _selectImage[index].SetActive(true);
    }

    public void EndSelect()
    {
        //選択した番号に応じて帰宅方法保存
        switch (index)
        {
            case 0:
                GameSetting._selectedMethod = ReturnMethod.Human;
                break;
            case 1:
                GameSetting._selectedMethod = ReturnMethod.Rocket;
                break;
            case 2:
                GameSetting._selectedMethod = ReturnMethod.Dog;
                break;
        }
        _fadePanel.SetActive(true);
        _fade.FadeIn();
        StartCoroutine(LoadSceneWait());
    }

    private IEnumerator LoadSceneWait()
    {
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene("Main");
    }

    private IEnumerator PanelOff()
    {
        yield return new WaitForSeconds(0.7f);
        _fadePanel.SetActive(false);
    }
}
