using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

public class StageGenerator : MonoBehaviour
{
    [Header("Start Stage")]
    [SerializeField] private Stage startStagePrefab;

    [Header("Random Stage Prefabs")]
    [SerializeField] private Stage[] stagePrefabs;

    [Header("Initial Settings")]
    [SerializeField] private int initialStageCount = 2;

    private readonly List<Stage> stages = new();

    private bool isGenerating;

    public IReadOnlyList<Stage> Stages => stages;

    // private void Start()
    // {
    //     InitializeAsync().Forget();
    // }

    /// <summary>
    /// ゲーム開始時のステージ生成
    /// START + ランダムステージ2枚
    /// </summary>
    public async UniTask InitializeAsync()
    {
        // START生成
        Stage startStage = Instantiate(
            startStagePrefab,
            transform
        );

        startStage.Initialize(0);

        stages.Add(startStage);

        // 最初の2枚を生成
        for (int i = 0; i < initialStageCount; i++)
        {
            await GenerateNextStageAsync();
        }
    }

    /// <summary>
    /// 次のステージを生成
    /// </summary>
    private async UniTask GenerateNextStageAsync()
    {
        // 二重生成防止
        if (isGenerating)
            return;

        isGenerating = true;

        // 現在一番最後にあるステージ
        Stage previousStage = stages[^1];

        // ランダムPrefab選択
        Stage prefab = GetRandomStagePrefab();

        // Instantiate
        Stage newStage = Instantiate(prefab);

        // ステージを接続
        ConnectStage(previousStage, newStage);

        // ステージ番号
        int stageIndex = stages.Count;

        newStage.Initialize(stageIndex);

        // 管理リストへ追加
        stages.Add(newStage);

        // 通過イベントを購読
        SubscribeStage(newStage);

        isGenerating = false;

        // 1フレーム待機
        await UniTask.Yield();
    }

    /// <summary>
    /// ランダムなステージPrefabを取得
    /// </summary>
    private Stage GetRandomStagePrefab()
    {
        int index = Random.Range(0, stagePrefabs.Length);

        return stagePrefabs[index];
    }

    /// <summary>
    /// 前のステージと新しいステージを接続
    /// </summary>
    private void ConnectStage(Stage previousStage, Stage newStage)
    {
        Transform previousEnd = previousStage.EndPoint;
        Transform newStart = newStage.StartPoint;

        // 新しいStageの位置をStartPoint基準で調整
        Vector3 positionOffset =
            newStage.transform.position - newStart.position;

        newStage.transform.position =
            previousEnd.position + positionOffset;

        // StartPointの向きをEndPointに合わせる
        Quaternion rotationOffset =
            newStage.transform.rotation *
            Quaternion.Inverse(newStart.rotation);

        newStage.transform.rotation =
            previousEnd.rotation * rotationOffset;
    }

    /// <summary>
    /// Stageの通過イベントを購読
    /// </summary>
    private void SubscribeStage(Stage stage)
    {
        StagePassTrigger trigger =
            stage.GetComponentInChildren<StagePassTrigger>();

        if (trigger == null)
        {
            Debug.LogWarning(
                $"Stage {stage.StageIndex} に " +
                $"StagePassTrigger がありません"
            );

            return;
        }

        trigger.OnPassed
            .Subscribe(_ =>
            {
                GenerateNextStageAsync().Forget();
            })
            .AddTo(stage.gameObject);
    }
}