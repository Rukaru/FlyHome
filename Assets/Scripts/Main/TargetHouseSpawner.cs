
using UnityEngine;
public class TargetHouseSpawner : MonoBehaviour
{
    [Header("生成するもの")]
    [SerializeField] Transform _player;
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
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnTargetHosue();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnTargetHosue()
    {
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
        Vector3 housePos = new Vector3(targetHouseX, _player.position.y, 0f);
    }
}
