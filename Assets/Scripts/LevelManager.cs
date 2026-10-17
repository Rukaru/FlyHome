using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance {get; private set;}
    [SerializeField] GameObject _playerPrefab;
    [SerializeField] Transform _transform;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Instantiate(_playerPrefab, _transform.position, Quaternion.identity);
    }
}
