using System;
using UnityEngine;

public class SkyFollow : MonoBehaviour
{
    [SerializeField] Transform _camera;
    private float _fixedY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _fixedY = transform.position.y;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = new Vector3(_camera.position.x, _fixedY, transform.position.z);
    }
}
