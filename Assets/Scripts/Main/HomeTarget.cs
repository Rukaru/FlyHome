
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeTarget : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        PlayerLaucher playerLaucher = collision.GetComponent<PlayerLaucher>();
        if(playerLaucher != null)
        {
            playerLaucher.ArriveHome();
        }
    }
}
