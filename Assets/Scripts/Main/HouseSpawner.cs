using UnityEngine;

public class HouseSpawner : MonoBehaviour
{
    [SerializeField] GameObject _housePrefab;
    [SerializeField] int _houseCount = 5;
    [SerializeField] float _houseWidth = 10f;

    private float _nextX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _nextX = transform.position.x;

        for(int i = 0; i <_houseCount; i++)
        {
            SpawnHouse();
        }
    }

    // Update is called once per frame
    void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if(player.transform.position.x + 30f > _nextX)
        {
            SpawnHouse();
        }
    }

    void SpawnHouse()
    {
        Instantiate(_housePrefab, 
                    new Vector3(_nextX, transform.position.y, 0f),
                    Quaternion.identity);

        _nextX += _houseWidth;

    }
}
