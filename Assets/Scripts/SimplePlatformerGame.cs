using UnityEngine;
using UnityEngine.SceneManagement;

public class SimplePlatformerGame : MonoBehaviour
{
    public static SimplePlatformerGame Instance { get; private set; }

    private CollectibleItem[] coins;
    private PlayerController2D player;
    private int collectedCoins;
    private bool levelComplete;

    public bool IsPlaying
    {
        get { return !levelComplete; }
    }

    public bool HasAllCoins
    {
        get { return coins != null && coins.Length > 0 && collectedCoins >= coins.Length; }
    }

    private void Awake()
    {
        Instance = this;
        Physics2D.gravity = new Vector2(0f, -9.81f);
        player = FindAnyObjectByType<PlayerController2D>();
        coins = FindObjectsByType<CollectibleItem>(FindObjectsInactive.Include);
    }

    public void CollectCoin(CollectibleItem coin)
    {
        if (levelComplete || coin == null || !coin.Collect())
        {
            return;
        }

        collectedCoins++;
    }

    public void ReachGoal()
    {
        if (levelComplete || !HasAllCoins)
        {
            return;
        }

        levelComplete = true;
        Debug.Log("you win!");

        if (player != null)
        {
            player.StopMoving();
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
