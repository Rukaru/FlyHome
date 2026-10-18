using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class DistanceManager : MonoBehaviour
{
    [Header("参考")]
    [SerializeField] Transform _player;
    [SerializeField] Transform _homeTarget;
    [SerializeField] PlayerLaucher _playerLaucher;

    [Header("UI")]
    [SerializeField] Slider _distanceSlider;
    [SerializeField] TMP_Text _distanceText;

    private float _startPos;
    private bool _hasArrived;

    void Start()
    {
        //ゲーム開始時の家までの距離保存
        _startPos = Mathf.Abs(_homeTarget.position.x - _player.position.x);

        _distanceSlider.minValue = 0f;
        _distanceSlider.maxValue = 1f;
        _distanceSlider.value = 0f;

        UpdateDistanceUI();
    }

    void Update()
    {
        //射前は距離表示を更新しない
        if (!_playerLaucher.IsFlying) return;

        UpdateDistanceUI();
    }

    void UpdateDistanceUI()
    {
        //現在の家までの距離
        float remainingDistance = Mathf.Abs(_homeTarget.position.x - _player.position.x);

        _distanceText.text = $"家までの距離：{Mathf.CeilToInt(remainingDistance)} m";

        //スタートから家まで、どれくらい進んだか
        float progress = 0f;
        if(_startPos > 0f)
        {
            progress = 1f - remainingDistance / _startPos;
        }

        _distanceSlider.value = Mathf.Clamp01(progress);

        // if (!_hasArrived &&remainingDistance <= _arrivalDistance)
        // {
        //     _hasArrived = true;
        //     Debug.Log("帰宅成功！");
        //     //あとでリザルト画面などの処理を追加する
        // }
    }
}
