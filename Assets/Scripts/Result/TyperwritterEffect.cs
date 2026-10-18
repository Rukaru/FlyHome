using UnityEngine;
using TMPro;
using System.Collections;

public class TyperwritterEffect : MonoBehaviour
{
    [SerializeField] TMP_Text _text;
    [SerializeField] float _interval = 0.05f;

    private Coroutine _typingCoroutine;
    private bool _isTyping = false; // タイピング中かどうか
    private string _currentMessage = ""; // 現在表示しているメッセージ


    public void Play()
    {
        if (_typingCoroutine != null)
        {
            StopCoroutine(_typingCoroutine);
        }

        _typingCoroutine = StartCoroutine(TypeText());
    }

    private IEnumerator TypeText()
    {
        _text.maxVisibleCharacters = 0;
        // 表示する文字数を少しずつ増やす
        for (int i = 1; i <= _text.textInfo.characterCount; i++)
        {
            _text.maxVisibleCharacters = i;
            yield return new WaitForSeconds(_interval);
        }

        _typingCoroutine = null;
    }

    void Start()
    {
        Play();
    }

    void Update()
    {
        // Ctrlキーでスキップ
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
        {
            HandleCtrlSkip();
        }
    }

    void HandleCtrlSkip()
    {
        if(_isTyping)
        {
            StopCoroutine(_typingCoroutine);
            _isTyping = false;
        }
        else
        {
            Play();
        }
    }


}
