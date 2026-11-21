using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RocketBoostUI : MonoBehaviour
{
    [SerializeField] GameObject _boostPanel;
    [SerializeField] Button _boostButton;
    [SerializeField] GameObject[] _boostIcons;

    RocketController _rocket;
    //生成されたロケットを登録する
    public void SetRocket(RocketController rocket)
    {
        _rocket = rocket;
        _boostPanel.SetActive(_rocket != null);

        Debug.Log("SetRocketが呼ばれた！");
        Debug.Log("Rocket：" + _rocket);

        UpdateBoostIcons();
    }

    public void OnBoostButton()
    {
        if (_rocket == null) return;

        // 加速に成功した場合だけ画像を更新
        if (_rocket.Boost())
        {
            AudioManager.Instance.BoostSE();
            UpdateBoostIcons();
        }
    }

    private void UpdateBoostIcons()
    {
        int remaining = _rocket.RemainingCount;
        for(int i =0; i < _boostIcons.Length; i++)
        {
            _boostIcons[i].SetActive(i < remaining);
        }
    }

    void Update()
    {
        if (_rocket == null) return;
        _boostButton.interactable = _rocket.CanBoost;
    }
}
