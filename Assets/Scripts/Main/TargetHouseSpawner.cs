
using Unity.VisualScripting;
using UnityEngine;
public class TargetHouseSpawner : MonoBehaviour
{
    [Header("人において家までの距離")]
    [SerializeField] float _humanMinDis = 15f;
    [SerializeField] float _humanMaxDis = 35f;

    [Header("ロケットにおいて家までの距離")]
    [SerializeField] float _rocketMinDis = 100f;
    [SerializeField] float _rocketMaxDis = 200f;

    [Header("犬において家までの距離")]
    [SerializeField] float _dogMinDis = 30f;
    [SerializeField] float _dogMaxDis = 150f;
    
    [Header("参考")]
    [SerializeField] DistanceManager _distanceManager;
    [SerializeField] PlayerPrefabSpawner _playerPrefabSpawner;
    [SerializeField] GameObject _targetHousePrefab;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnTargetHosue();
    }
    void SpawnTargetHosue()
    {
        Transform player = _playerPrefabSpawner.SpawnedPlayer;
        if (player == null)
        {
            Debug.LogError("プレイヤーが生成されていません！");
            return;
        }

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

        float targetHouseX = player.position.x + distance;
        Vector3 housePos = new Vector3(targetHouseX, 1f, 0f);

        GameObject house = Instantiate(_targetHousePrefab, housePos, Quaternion.identity);


        FlightResultController resultController = player.GetComponentInChildren<FlightResultController>();
        Transform actualPlayer = player.transform;
        if (actualPlayer != null) 
        {
            actualPlayer = resultController.transform;
        }
        _distanceManager.SetPlayer(actualPlayer);
        _distanceManager.SetHomeTarget(house.transform);

        if(resultController != null)
        {
            resultController.SetHomeTarget(house.transform);
        }
        else
        {
            Debug.LogError("FlightResultControllerが見つかりません！");
        }
    }
}
