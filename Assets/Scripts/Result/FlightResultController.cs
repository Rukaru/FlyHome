
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class FlightResultController : MonoBehaviour
{
    [Header("停止判定")]
    [SerializeField] private float _stopSpeed = 0.1f;
    [SerializeField] private float _stopDuration = 0.5f;

    [Header("帰宅判定")]
    [SerializeField] private float _arriveDistance = 5f;

    private FadeManager _fadeManager;
    private Rigidbody2D _rb;
    private Transform _homeTarget;

    private bool _isMonitoring;
    private bool _isFinished;
    private bool _hasMoved;

    private float _stoppedTime;
    private float _elapsedTime;

    void Start()
    {
        _fadeManager = FadeManager.Instance;
        FadeManager.NextSceneName = "Result";
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // 家の位置を受け取る
    public void SetHomeTarget(Transform house)
    {
        _homeTarget = house;
    }

    // 発射したタイミングで呼び出す
    public void BeginFlight()
    {
        if (_isFinished) return;

        _isMonitoring = true;
        _hasMoved = false;
        _stoppedTime = 0f;
        _elapsedTime = 0f;
    }

    private void Update()
    {
        if (!_isMonitoring || _isFinished) return;

        _elapsedTime += Time.deltaTime;

        float speed = _rb.linearVelocity.magnitude;

        // 一度でも十分に動いたか確認
        if (speed > _stopSpeed)
        {
            _hasMoved = true;
            _stoppedTime = 0f;
        }
        else if (_hasMoved && _elapsedTime >= 0.3f)
        {
            _stoppedTime += Time.deltaTime;
        }

        // 一定時間停止したらゲーム終了
        if (_stoppedTime >= _stopDuration)
        {
            FinishGame();
        }
    }

    public void FinishGame()
    {
        if (_isFinished) return;

        _isFinished = true;
        _isMonitoring = false;

        if (_homeTarget == null)
        {
            Debug.LogError("家の位置が設定されていません！");
            return;
        }

        // 家までのX方向の距離
        float distance = Mathf.Abs(
            _homeTarget.position.x - transform.position.x
        );

        // 結果を保存
        GameResultData.RemainingDistance = distance;
        GameResultData.HasArrived = distance <= _arriveDistance;

        Debug.Log($"家までの距離：{distance}m");
        Debug.Log($"帰宅成功：{GameResultData.HasArrived}");

        _fadeManager.StartFade();
    }
}
