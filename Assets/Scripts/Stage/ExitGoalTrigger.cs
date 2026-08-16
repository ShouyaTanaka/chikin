using System;
using UnityEngine;

public class ExitGoalTrigger : MonoBehaviour
{
    public static event Action<ExitGoalTrigger> PlayerReached;

    private bool isReached;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isReached)
        {
            return;
        }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        var Player = other.GetComponent<Player>();

        if (Player.score == 0) return;

        isReached = true;
        PlayerReached?.Invoke(this);
    }
}
