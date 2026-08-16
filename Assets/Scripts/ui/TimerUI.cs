using DG.Tweening;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class TimerUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image hourglass;
    [SerializeField] private Image tensNumber;
    [SerializeField] private Image onesNumber;

    [Header("Number Images")]
    [SerializeField] private Sprite[] numberSprites;

    private void Start()
    {
        GameManager.Instance.RemainingTime
            .Subscribe(time =>
            {
                UpdateTimer(time);
            })
            .AddTo(this);
    }

    private void UpdateTimer(int time)
    {
        int tens = time / 10;
        int ones = time % 10;

        tensNumber.sprite = numberSprites[tens];
        onesNumber.sprite = numberSprites[ones];

        RotateHourglass();
    }

    private void RotateHourglass()
    {
        hourglass.transform
            .DORotate(
                new Vector3(0f, 0f, 180f),
                0.3f
            )
            .SetRelative()
            .SetEase(Ease.OutBack);
    }
}