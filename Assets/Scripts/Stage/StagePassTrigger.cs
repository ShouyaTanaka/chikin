using UniRx;
using UnityEngine;

public class StagePassTrigger : MonoBehaviour
{
    public Subject<Unit> OnPassed { get; } = new();

    private bool isPassed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPassed)
            return;

        if (!other.CompareTag("Player"))
            return;

        isPassed = true;

        OnPassed.OnNext(Unit.Default);
    }

    private void OnDestroy()
    {
        OnPassed.Dispose();
    }
}