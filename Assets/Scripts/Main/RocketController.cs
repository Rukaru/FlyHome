using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.WSA;

public class RocketController : MonoBehaviour
{
    [Header("ロケット設定")]
    [SerializeField] GameObject _fire;
    [SerializeField] Transform _rocket;

    [Header("上昇設定")]
    [SerializeField] float _limitHeight = 27f;
    [SerializeField] private float _speed = 3f;

    [Header("回転設定")]
    [SerializeField] private float _rotateDur = 1.5f;
    [SerializeField] private float _targetRot = -90f;

    [SerializeField] float _lauchDelay;
    [SerializeField] private Rigidbody2D _rb;

    [Header("追加加速")]
    [SerializeField] float _boostPower = 5f;
    [SerializeField] int _maxBoostCount = 3;
    [Header("炎の拡大設定")]
    [SerializeField] private float _fireScaleIncrease = 0.1f;
    [SerializeField] private Vector3 _startFireScale = Vector3.one;


    [Header("着地・停止")]
    [SerializeField] private float _groundStopSpeed = 5f;
    private bool _hasLanded = false;

    // 水平飛行を開始したか
    private bool _isFlying = false;
    private int _boostCount = 0;
    private bool _canBoost = false;
    private bool _isFly;

    // 残り加速回数
    public int RemainingCount => _maxBoostCount - _boostCount;

    // 現在加速できるか
    public bool CanBoost => _canBoost && _boostCount < _maxBoostCount;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _fire.SetActive(false);
        _rb.gravityScale = 0f;
        // 炎の初期サイズを固定
        _fire.transform.localScale = _startFireScale;
        
        Debug.Log("初期Fire Scale：" + _startFireScale);

        StartCoroutine(LaunchRoutine());
    }

    private IEnumerator LaunchRoutine()
    {
        yield return new WaitForSeconds(_lauchDelay);

        _isFly = true;
        _fire.SetActive(true);

        _rb.linearVelocity = Vector2.up * _speed;
        float targetY = transform.position.y + _limitHeight;

        while(transform.position.y < targetY)
        {
            yield return null;
        }
        //上昇停止
        _rb.linearVelocity = Vector2.zero;
        Debug.Log("目標の高さに到達！");

        yield return StartCoroutine(RotateRocket());
        // 水平飛行開始
        _canBoost = true;
        _isFlying = true;

        _rb.linearVelocity = Vector2.right * _speed;

        // 停止判定を開始
        FlightResultController resultController =
            GetComponent<FlightResultController>();

        if (resultController != null)
        {
            resultController.BeginFlight();
        }
    }

    private IEnumerator RotateRocket()
    {
        float starPos = transform.eulerAngles.z;
        float elapsedTime = 0f;

        while (elapsedTime < _rotateDur)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / _rotateDur;
            float angle = Mathf.LerpAngle(starPos, _targetRot, t);

            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            yield return null;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, _targetRot);
        _rb.gravityScale = .2f;
    }

    private void FixedUpdate()
    {
        if(!_hasLanded) return;
        Vector2 velocity = _rb.linearVelocity;
        // X方向の速度を徐々に0へ近づける
        velocity.x = Mathf.MoveTowards(velocity.x, 
                                        0f, 
                                        _groundStopSpeed * Time.fixedDeltaTime);

        // 速度を反映
        _rb.linearVelocity = velocity;
    }

    public bool Boost()
    {
        if(!CanBoost) return false;
        _boostCount++;
        // 前方向に加速
        _rb.AddForce(
            Vector2.right * _boostPower,
            ForceMode2D.Impulse
        );

        // 現在のスケールを取得
        Vector3 fireScale = _startFireScale;
    
        // Yだけマイナス方向へ大きくする
            fireScale.y = (
            _startFireScale.y +
            _fireScaleIncrease * _boostCount
        );

        // スケールを反映
        _fire.transform.localScale = fireScale;
        return true;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if(!_isFlying || _hasLanded) return;
        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if(contact.normal.y > .5f)
                {
                    _hasLanded = true;
                    //追加加速禁止
                    _isFlying = false;
                    _canBoost = false;
                    _fire.SetActive(false);
                    Debug.Log("着地！追加加速できません。");
                    break;     
                }
            }
        }
    }
}
