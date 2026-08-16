using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject root;
    [SerializeField] private GameObject clearRoot;
    [SerializeField] private GameObject gameOverRoot;
    [SerializeField] private GameObject scoreText;

    private bool isBound;
    private IDisposable scoreSubscription;

    private void Awake()
    {
        SetActiveSafe(clearRoot, false);
        SetActiveSafe(gameOverRoot, false);
        SetActiveSafe(scoreText, false);
        UpdateScoreText(0);
    }

    private void OnEnable()
    {
        TryBindState();
    }

    private void Start()
    {
        TryBindState();
    }

    private void TryBindState()
    {
        if (isBound || GameManager.Instance == null)
        {
            return;
        }

        isBound = true;

        GameManager.Instance.State
            .Subscribe(OnStateChanged)
            .AddTo(this);

        scoreSubscription?.Dispose();
        scoreSubscription = GameManager.Instance.Score
            .Subscribe(score =>
            {
                if (GameManager.Instance.State.Value == GameManager.GameState.Result ||
                    GameManager.Instance.State.Value == GameManager.GameState.GameOver)
                {
                    UpdateScoreText(GameManager.Instance.State.Value == GameManager.GameState.GameOver ? 0 : score);
                }
            })
            .AddTo(this);
    }

    private void OnStateChanged(GameManager.GameState state)
    {
        bool isResult = state == GameManager.GameState.Result;
        bool isGameOver = state == GameManager.GameState.GameOver;

        bool showRoot = isResult || isGameOver;

        // rootにこのオブジェクト自身が設定されている場合は
        // 非アクティブ化すると再表示の購読処理が止まるため無効化しない。
        if (root != null && root != gameObject)
        {
            root.SetActive(showRoot);
        }

        SetActiveSafe(clearRoot, isResult);
        SetActiveSafe(gameOverRoot, isGameOver);
        SetActiveSafe(scoreText, isResult || isGameOver);

        int displayScore = 0;
        if (GameManager.Instance != null)
        {
            displayScore = isGameOver ? 0 : GameManager.Instance.Score.Value;
        }

        UpdateScoreText(displayScore);
    }

    private void UpdateScoreText(int score)
    {
        if (scoreText == null)
        {
            return;
        }
        Text scoreT = scoreText.GetComponent<Text>();
        scoreT.text = "獲得額は...: " + score.ToString();
    }

    private static void SetActiveSafe(GameObject target, bool isActive)
    {
        if (target == null)
        {
            return;
        }

        target.SetActive(isActive);
    }
}
