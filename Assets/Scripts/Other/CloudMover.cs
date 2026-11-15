
using UnityEngine;

public class CloudMover : MonoBehaviour
{
    [Header("雲の設定")]
    [SerializeField] private Transform _cloudA;
    [SerializeField] private Transform _cloudB;
    [SerializeField] private Transform _cloudC;
    [SerializeField] private Transform _cloudD;
    [SerializeField] private Transform _cloudE;



    [Header("移動設定")]
    [SerializeField] private float _speed = 0.3f;
    [SerializeField] private float _loopWidth = 8f;

    void Update()
    {
        // 雲を左に移動
        _cloudA.localPosition += Vector3.left * _speed * Time.deltaTime;
        _cloudB.localPosition += Vector3.left * _speed * Time.deltaTime;
        _cloudC.localPosition += Vector3.left * _speed * Time.deltaTime;
        _cloudD.localPosition += Vector3.left * _speed * Time.deltaTime;
        _cloudE.localPosition += Vector3.left * _speed * Time.deltaTime;

        // 左端まで移動したら右側へ戻す
        if (_cloudA.localPosition.x < -_loopWidth)
        {
            _cloudA.localPosition += Vector3.right * _loopWidth * 2f;
        }

        if (_cloudB.localPosition.x < -_loopWidth)
        {
            _cloudB.localPosition += Vector3.right * _loopWidth * 2f;
        }
        
        if (_cloudC.localPosition.x < -_loopWidth)
        {
            _cloudC.localPosition += Vector3.right * _loopWidth * 3f;
        }

        if (_cloudD.localPosition.x < -_loopWidth)
        {
            _cloudD.localPosition += Vector3.right * _loopWidth * 4f;
        }
        if (_cloudE.localPosition.x < -_loopWidth)
        {
            _cloudE.localPosition += Vector3.right * _loopWidth * 5f;
        }

    }
}
