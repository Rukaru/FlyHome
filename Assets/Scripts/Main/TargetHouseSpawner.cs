
using UnityEngine;
public class TargetHouseSpawner : MonoBehaviour
{

    private Transform _player;
    [SerializeField] GameObject _targetHousePrefab;

    [Header("人において家までの距離")]
    [SerializeField] float _humanMinDis = 15f;
    [SerializeField] float _humanMaxDis = 37f;

    [Header("ロケットにおいて家までの距離")]
    [SerializeField] float _rocketMinDis = 100f;
    [SerializeField] float _rocketMaxDis = 200f;

    [Header("犬において家までの距離")]
    [SerializeField] float _dogMinDis = 30f;
    [SerializeField] float _dogMaxDis = 150f;
    
    [Header("参考")]
    [SerializeField] DistanceManager _distanceManager;
    [SerializeField] PlayerLaucher _playerLaucher;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnTargetHosue();
    }
    void SpawnTargetHosue()
    {
        _player = _playerLaucher.transform;
        float minDis = 0;
        float maxDis = 0;

        switch (GameSetting._selectedMethod)
        {
            case ReturnMethod.Human:
                minDis = _humanMinDis;
                maxDis = _humanMaxDis;
                break;
            case ReturnMethod.Rocket:
                minDis = _rocketMinDis;
                maxDis = _rocketMaxDis;
                break;
            case ReturnMethod.Dog:
                minDis = _dogMinDis;
                maxDis = _dogMaxDis;
                break;
        }

        float distance = Random.Range(minDis, maxDis);

        float targetHouseX = _player.position.x + distance;
        Vector3 housePos = new Vector3(targetHouseX, 1f, 0f);

        GameObject house = Instantiate(_targetHousePrefab, housePos, Quaternion.identity);

       _distanceManager.SetHomeTarget(house.transform);
        _playerLaucher.SetHomeTarget(house.transform);
    }
}
