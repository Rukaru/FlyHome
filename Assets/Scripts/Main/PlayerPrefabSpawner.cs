using Unity.VisualScripting;
using UnityEngine;
using Cinemachine;

public class PlayerPrefabSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] GameObject _humanPrefab;
    [SerializeField] GameObject _rocketPrefab;
    [SerializeField] GameObject _dogPrefab;
    [Header("ロケットUI")]
    [SerializeField] private RocketBoostUI _rocketBoostUI;

    [SerializeField] Transform _spawnPoint;
    public Transform SpawnedPlayer {get; private set;}

    [SerializeField] private CinemachineVirtualCamera _virtualCamera;
    //[SerializeField] GameObject _playerImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject prefab = null;

        switch (GameSetting._selectedMethod)
        {
            case ReturnMethod.Human:
                prefab = _humanPrefab;
                break;
            case ReturnMethod.Rocket:
                prefab = _rocketPrefab;
                break;
            case ReturnMethod.Dog:
                prefab = _dogPrefab;
                break;
        }

        if(prefab != null)
        {
            GameObject player = Instantiate(prefab, _spawnPoint.position, Quaternion.identity);
            if (GameSetting._selectedMethod == ReturnMethod.Rocket)
            {
                RocketController rocket =
                    player.GetComponent<RocketController>();

                if (rocket != null)
                {
                    _rocketBoostUI.SetRocket(rocket);
                }
                else
                {
                    Debug.LogError("RocketControllerが見つかりません！");
                }
            }
            SpawnedPlayer = player.transform;


            FlightResultController flightResult = player.GetComponentInChildren<FlightResultController>();
            if (flightResult != null)
            _virtualCamera.Follow = flightResult.transform;
            
        }
    }

}
