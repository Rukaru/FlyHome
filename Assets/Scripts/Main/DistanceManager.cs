using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class DistanceManager : MonoBehaviour
{
    [Header("参考")]
    private Transform _homeTarget;
    private Transform _player;

    [Header("UI")]
    [SerializeField] Slider _distanceSlider;
    [SerializeField] TMP_Text _distanceText;

    private float _startPos;
   
    private void Awake()
    {
        _distanceSlider.minValue = 0f;
        _distanceSlider.maxValue = 1f;
        _distanceSlider.value = 0f;
    }

    void Start()
    {
        UpdateDistanceUI();
    }

    void Update()
    {
        //射前は距離表示を更新しない
        if(_player == null || _homeTarget == null) return;
        
        UpdateDistanceUI();
    }

    public void SetHomeTarget(Transform house)
    {
        _homeTarget = house;

        if(_player != null)
        {
            _startPos = Mathf.Abs(_homeTarget.position.x - _player.position.x);   
        }
    }

    public void SetPlayer(Transform player)
    {
        _player = player;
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
    }
}
