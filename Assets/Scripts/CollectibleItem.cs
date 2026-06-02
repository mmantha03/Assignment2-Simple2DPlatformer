using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() != null && SimplePlatformerGame.Instance != null)
        {
            SimplePlatformerGame.Instance.CollectCoin(this);
        }
    }

    public bool Collect()
    {
        if (collected)
        {
            return false;
        }

        collected = true;
        gameObject.SetActive(false);
        return true;
    }
}
