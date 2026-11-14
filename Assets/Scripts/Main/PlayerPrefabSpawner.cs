using Unity.VisualScripting;
using UnityEngine;

public class PlayerPrefabSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] GameObject _humanPrefab;
    [SerializeField] GameObject _rocketPrefab;
    [SerializeField] GameObject _dogPrefab;

    [SerializeField] Transform _spawnPoint;
    public Transform SpawnedPlayer {get; private set;}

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
            SpawnedPlayer = player.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
