using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [Header("Game Settings")]
    [SerializeField] private float gameTime = 90f;
    [Min(0f)]
    [SerializeField] private float resultDisplaySeconds = 2f;
    [SerializeField] private int rankingSize = 5;

    // ゲーム状態
    public enum GameState
    {
        Loading,
        CountDown,
        Playing,
        GameOver,
        Result
    }

    private readonly ReactiveProperty<GameState> _state =
        new ReactiveProperty<GameState>(GameState.Loading);

    public IReadOnlyReactiveProperty<GameState> State => _state;

    // 残り時間
    private readonly ReactiveProperty<int> _remainingTime =
    new ReactiveProperty<int>();

    // スコア
    private readonly ReactiveProperty<int> _score =
    new ReactiveProperty<int>(0);

    // 獲得したお宝
    private readonly ReactiveCollection<itemEffect> _obtainedTreasures =
    new ReactiveCollection<itemEffect>();

    private readonly Subject<itemEffect> _treasureObtained =
    new Subject<itemEffect>();

    private readonly ReactiveCollection<int> _rankingScores =
    new ReactiveCollection<int>();

    private IDisposable timerSubscription;
    private bool isFinishing;
    private bool hasCommittedRanking;

    public IReadOnlyReactiveProperty<int> RemainingTime => _remainingTime;
    public IReadOnlyReactiveProperty<int> Score => _score;
    public IReadOnlyReactiveCollection<itemEffect> ObtainedTreasures => _obtainedTreasures;
    public IObservable<itemEffect> OnTreasureObtained => _treasureObtained;
    public IReadOnlyReactiveCollection<int> RankingScores => _rankingScores;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (bgmAudioSource == null)
        {
            bgmAudioSource = GetComponent<AudioSource>();
        }

        if (bgmAudioSource == null)
        {
            bgmAudioSource = gameObject.AddComponent<AudioSource>();
        }

        bgmAudioSource.loop = true;
        bgmAudioSource.playOnAwake = false;

        RankingManager.SetMaxCount(Mathf.Max(1, rankingSize));
        RefreshRankingFromManager();
    }

    private void OnEnable()
    {
        ExitGoalTrigger.PlayerReached += OnExitGoalReached;
    }

    private void OnDisable()
    {
        ExitGoalTrigger.PlayerReached -= OnExitGoalReached;
        StopTimer();
    }

    private void OnDestroy()
    {
        _treasureObtained.Dispose();
    }

    private void Start()
    {
        // ゲームシーンに移動した後、ここからゲーム開始
        _ = InitializeGame();
    }


    /// <summary>
    /// ゲーム初期化
    /// </summary>
    private async UniTask InitializeGame()
    {
        // -------------------------
        // プレイヤー生成
        // -------------------------
        // GeneratePlayer();


        // -------------------------
        // マップ生成
        // -------------------------
        // GenerateMap();

        StageGenerator sg = FindAnyObjectByType<StageGenerator>();

        await sg.InitializeAsync();

        // 3カウント開始
        StartCountDown();
    }


    /// <summary>
    /// 3カウント
    /// </summary>
    void StartCountDown()
    {
        _state.Value = GameState.CountDown;

        Observable
            .Interval(TimeSpan.FromSeconds(1))
            .Take(3)
            .Select(count => 3 - (int)count)
            .StartWith(3)
            .Subscribe(
                count =>
                {
                    Debug.Log(count);
                },
                () =>
                {
                    Debug.Log("Start!");

                    StartGame();
                })
            .AddTo(this);
    }


    /// <summary>
    /// ゲーム開始
    /// </summary>
    void StartGame()
    {
        _state.Value = GameState.Playing;
        hasCommittedRanking = false;

        if (playBgmOnGameStart)
        {
            PlayGameBgm();
        }

        ResetRunData();

        _remainingTime.Value = (int)gameTime;

        timerSubscription = Observable
            .Interval(TimeSpan.FromSeconds(1))
            .Subscribe(tick =>
            {
                _remainingTime.Value--;

                if (_remainingTime.Value == 3)
                {
                    CreateDragon();
                }

                if (_remainingTime.Value <= 0)
                {
                    _remainingTime.Value = 0;
                    _ = EndGameAsync();
                }
            });
    }

    [Header("Dragon")]
    public GameObject Dragon;
    [SerializeField] private float dragonReachTime = 2f;
    [SerializeField] private float dragonSlowdownDistance = 1.5f;
    [SerializeField] private float dragonSpawnMargin = 1.5f;

    [Header("BGM")]
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioClip gameBgmClip;
    [SerializeField] private bool playBgmOnGameStart = true;

    private void PlayGameBgm()
    {
        if (bgmAudioSource == null)
        {
            return;
        }

        if (gameBgmClip != null)
        {
            bgmAudioSource.clip = gameBgmClip;
        }

        if (bgmAudioSource.clip == null)
        {
            Debug.LogWarning("Game BGM の AudioClip が設定されていません。");
            return;
        }

        bgmAudioSource.loop = true;
        bgmAudioSource.Play();
    }

    public void CreateDragon()
    {
        if (Dragon == null)
        {
            Debug.LogWarning("Dragon が未設定のため生成できません。");
            return;
        }

        Player player = FindAnyObjectByType<Player>();
        if (player == null)
        {
            Debug.LogWarning("Player を見つけられないためドラゴンを生成できません。");
            return;
        }

        Vector3 spawnPosition = player.transform.position;
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            float halfWidth = mainCamera.orthographicSize * mainCamera.aspect;
            spawnPosition.x = player.transform.position.x - (halfWidth + dragonSpawnMargin);
        }
        else
        {
            spawnPosition.x = player.transform.position.x - 8f;
        }

        spawnPosition.y = player.transform.position.y;

        GameObject dragon = Instantiate(Dragon, spawnPosition, Quaternion.identity);
        StartCoroutine(RushDragonToPlayer(dragon, player.transform));
    }

    private IEnumerator RushDragonToPlayer(GameObject dragon, Transform target)
    {
        if (dragon == null || target == null)
        {
            yield break;
        }

        float elapsed = 0f;
        float maxSpeed = 11f;

        while (elapsed < dragonReachTime)
        {
            Vector3 toTarget = target.position - dragon.transform.position;
            float distance = toTarget.magnitude;

            if (distance <= 0.05f)
            {
                dragon.transform.position = target.position;
                yield break;
            }

            float slowdownFactor = Mathf.Clamp01(1f - (distance / Mathf.Max(0.01f, dragonSlowdownDistance + 0.5f)));
            float moveSpeed = Mathf.Lerp(maxSpeed * 0.35f, maxSpeed, 1f - slowdownFactor);

            Vector3 moveDirection = toTarget.normalized;
            dragon.transform.position += moveDirection * moveSpeed * Time.deltaTime;

            elapsed += Time.deltaTime;
            yield return null;
        }

        dragon.transform.position = target.position;
    }

    private void StopTimer()
    {
        timerSubscription?.Dispose();
        timerSubscription = null;
    }

    private void OnExitGoalReached(ExitGoalTrigger trigger)
    {
        if (_state.Value != GameState.Playing || isFinishing)
        {
            return;
        }

        if (_remainingTime.Value <= 0)
        {
            return;
        }

        _ = CompleteByGoalAsync();
    }

    private async UniTask CompleteByGoalAsync()
    {
        isFinishing = true;
        StopTimer();

        _state.Value = GameState.Result;
        CommitRankingIfNeeded();

        await UniTask.Delay(TimeSpan.FromSeconds(GetResultDelaySeconds()));
        await FinishGame();
    }


    /// <summary>
    /// ゲーム終了
    /// </summary>
    private async UniTask EndGameAsync()
    {
        if (isFinishing)
        {
            return;
        }

        isFinishing = true;
        StopTimer();
        _remainingTime.Value = 0;

        _score.Value = 0;
        _state.Value = GameState.GameOver;
        CommitRankingIfNeeded();

        await UniTask.Delay(TimeSpan.FromSeconds(GetResultDelaySeconds()));
        // 終了処理
        _ = FinishGame();
    }

    public void ApplyTreasure(itemEffect effect, int scoreValue)
    {
        if (effect == null)
        {
            return;
        }

        int add = Mathf.Max(0, scoreValue);
        _score.Value += add;

        _obtainedTreasures.Add(effect);
        _treasureObtained.OnNext(effect);
    }

    private void ResetRunData()
    {
        _score.Value = 0;
        _obtainedTreasures.Clear();
    }

    private void CommitRankingIfNeeded()
    {
        if (hasCommittedRanking)
        {
            return;
        }

        hasCommittedRanking = true;
        AddScoreToRanking(_score.Value);
        SaveRanking();
    }

    private void AddScoreToRanking(int score)
    {
        RankingManager.AddScore(score);
        RefreshRankingFromManager();
    }

    private void RefreshRankingFromManager()
    {
        _rankingScores.Clear();

        foreach (int value in RankingManager.Scores)
        {
            _rankingScores.Add(value);
        }
    }

    private void SaveRanking()
    {
        RankingManager.Save();
    }

    private float GetResultDelaySeconds()
    {
        if (resultDisplaySeconds > 0f)
        {
            return resultDisplaySeconds;
        }

        Debug.LogWarning("resultDisplaySeconds が 0 以下のため 2 秒で表示します。");
        return 2f;
    }


    /// <summary>
    /// 終了処理
    /// </summary>
    private async UniTask FinishGame()
    {
        Debug.Log("ゲーム終了");

        await FadeManager.Instance.SwitchScene(Color.white, "TitleScene");
    }
}