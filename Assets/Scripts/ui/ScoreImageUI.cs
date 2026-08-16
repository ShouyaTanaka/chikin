using System;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class ScoreImageUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image[] digitImages;

    [Header("Number Sprites")]
    [SerializeField] private Sprite[] numberSprites;

    private System.IDisposable scoreSubscription;

    private void OnEnable()
    {
        BindToGameManager();
    }

    private void OnDisable()
    {
        scoreSubscription?.Dispose();
        scoreSubscription = null;
    }

    private void BindToGameManager()
    {
        scoreSubscription?.Dispose();

        var gameManager = GameManager.Instance ?? FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            return;
        }

        scoreSubscription = gameManager.Score
            .Subscribe(UpdateScoreView)
            .AddTo(this);

        UpdateScoreView(gameManager.Score.Value);
    }

    private void UpdateScoreView(int score)
    {
        if (digitImages == null || digitImages.Length == 0)
        {
            return;
        }

        if (numberSprites == null || numberSprites.Length < 10)
        {
            Debug.LogWarning("ScoreImageUI: numberSprites は 0-9 の10枚が必要です。");
            return;
        }

        string text = Mathf.Max(0, score).ToString();

        for (int i = 0; i < digitImages.Length; i++)
        {
            int srcIndex = text.Length - 1 - i;
            Image target = digitImages[digitImages.Length - 1 - i];
            if (target == null)
            {
                continue;
            }

            int digit = 0;
            if (srcIndex >= 0)
            {
                digit = text[srcIndex] - '0';
            }

            target.sprite = numberSprites[digit];
            target.enabled = true;
        }
    }
}
