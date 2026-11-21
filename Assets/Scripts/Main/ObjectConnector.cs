using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ObjectConnector : MonoBehaviour
{
    [Header("接続するオブジェクト")]
    [SerializeField] private Transform objectA;
    [SerializeField] private Transform objectB;

    private LineRenderer lineRenderer;
    private Color color;


    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;

        // 線の太さ
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;

        lineRenderer.SetColors(Color.brown, Color.brown);
    }

    void LateUpdate()
    {
        if (objectA == null || objectB == null)
            return;

        // 2つのオブジェクトの位置を取得
        lineRenderer.SetPosition(0, objectA.position);
        lineRenderer.SetPosition(1, objectB.position);
    }

    // 発射時に線を消す
    public void HideLine()
    {
        lineRenderer.enabled = false;
    }
}
