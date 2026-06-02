using UnityEngine;

public class RestartHazard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() != null && SimplePlatformerGame.Instance != null)
        {
            SimplePlatformerGame.Instance.RestartLevel();
        }
    }
}
