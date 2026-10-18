
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeTarget : MonoBehaviour
{
    private bool _hasArrived = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //すでに帰宅成功していたら何もしない
        if (_hasArrived) return;

        // Playerタグが付いたオブジェクトか確認
        if (collision.CompareTag("Player"))
        {
            _hasArrived = true;
            Debug.Log("帰宅成功！");

            SceneManager.LoadScene("Result");
        }
    }
}
