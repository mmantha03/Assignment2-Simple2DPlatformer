using UnityEngine;

public class GoalFlag2D : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() != null && SimplePlatformerGame.Instance != null)
        {
            SimplePlatformerGame.Instance.ReachGoal();
        }
    }
}
