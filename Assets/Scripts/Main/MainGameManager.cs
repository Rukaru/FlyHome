using UnityEngine;

public class MainGameManager : MonoBehaviour
{   
    [Header("帰宅方法ごとの操作スクリプト")]
    [SerializeField] Behaviour _humanContr;
    [SerializeField] Behaviour _rocketContr;
    [SerializeField] Behaviour _dogContr;

    void Awake()
    {
        _humanContr.enabled = false;
        _rocketContr.enabled = false;
        _dogContr.enabled = false;

        switch (GameSetting._selectedMethod)
        {
            case ReturnMethod.Human:
                _humanContr.enabled = true;
                break;
            case ReturnMethod.Rocket:
                _rocketContr.enabled = true;
                break;
            case ReturnMethod.Dog:
                _dogContr.enabled = true;
                break;
        }
    }

}
