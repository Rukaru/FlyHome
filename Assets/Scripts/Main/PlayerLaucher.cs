using UnityEngine;

public class PlayerLaucher : MonoBehaviour
{
    [Header("発射")]
    [SerializeField] float _maxPullDistance = 1f;
    [SerializeField] float _flyForce = 10f;
    private Rigidbody2D _rb;
    private SpriteRenderer _sprite;
    private Vector2 _startPos;
    [Header("終わり判定")]
    private bool _isFly;

    [Header("発射軌跡")]
    [SerializeField] GameObject _dotPrefab;
    [SerializeField] float _dotTimeInterval = .05f;
    private GameObject[] dotObjs = new GameObject[20];

    private float _currentTime;
    public bool IsFlying => _isFly;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        GetComponent<Rigidbody2D>().isKinematic = true;
        _sprite = GetComponentInChildren<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
        
        _startPos = transform.position;
        //_rb.isKinematic = true;

        for(int i =0; i < dotObjs.Length; i++)
        {
            dotObjs[i] = Instantiate(_dotPrefab);
            dotObjs[i].transform.parent = transform;
            dotObjs[i].SetActive(false);
        }
    }

    private void OnMouseDown()
    {
        _sprite.color = Color.red;
    }
    
    /// <summary>
    /// プレイヤー発射
    /// </summary>
    private void OnMouseDrag()
    {
        if(_isFly) return;

        Vector2 Position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if(Vector2.Distance(_startPos, Position) > _maxPullDistance)
            Position = (Position - _startPos).normalized * _maxPullDistance + _startPos;

        if(Position.x > _startPos.x)
        {
            Position.x = _startPos.x;
        }

        transform.position = Position;
        UpdateDotObjects();
    }

    private void OnMouseUp()
    {
        if(_isFly) return;

        _sprite.color = Color.white;
        var Force = (_startPos - (Vector2)transform.position) * _flyForce;
        _rb.isKinematic = false;
        _rb.AddForce(Force, ForceMode2D.Impulse);

        for(int i =0; i < dotObjs.Length; i++)
            dotObjs[i].SetActive(false);

        _isFly = true;

        // 共通の終了判定を開始
        GetComponent<FlightResultController>().BeginFlight();
    }

    /// <summary>
    /// 発射の軌跡
    /// </summary>
    private void UpdateDotObjects()
    {
        var Force = (_startPos - (Vector2)transform.position) * _flyForce;
        _currentTime = _dotTimeInterval;
        for(int i =0; i < dotObjs.Length; i++)
        {
            dotObjs[i].SetActive(true);
            var Position = new Vector2();
            Position.x = (transform.position.x + Force.x * _currentTime);
            Position.y = (transform.position.y + Force.y * _currentTime) - (Physics2D.gravity.magnitude * _currentTime * _currentTime) / 2;

            dotObjs[i].transform.position = Position;
            _currentTime += _dotTimeInterval;
        }   
    }
}
