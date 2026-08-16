using System;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class TreasurePickupUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject root;
    [SerializeField] private Image treasureImage;
    [SerializeField] private Text treasureNameText;

    [Header("Settings")]
    [SerializeField] private float showSeconds = 1.5f;

    private IDisposable hideTimer;
    private IDisposable treasureSubscription;

    private void Awake()
    {
        SetRootActive(false);
    }

    private void OnEnable()
    {
        BindToGameManager();
    }

    private void OnDisable()
    {
        treasureSubscription?.Dispose();
        treasureSubscription = null;
    }

    private void BindToGameManager()
    {
        treasureSubscription?.Dispose();

        var gameManager = GameManager.Instance ?? FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            return;
        }

        treasureSubscription = gameManager.OnTreasureObtained
            .Subscribe(ShowTreasure)
            .AddTo(this);
    }

    private void OnDestroy()
    {
        hideTimer?.Dispose();
    }

    private void ShowTreasure(itemEffect effect)
    {
        if (effect == null)
        {
            return;
        }

        if (treasureImage != null)
        {
            treasureImage.sprite = effect.TreasureSprite;
            treasureImage.enabled = effect.TreasureSprite != null;
        }

        if (treasureNameText != null)
        {
            treasureNameText.text = effect.TreasureName;
        }

        SetRootActive(true);

        hideTimer?.Dispose();
        hideTimer = Observable
            .Timer(TimeSpan.FromSeconds(Mathf.Max(0.1f, showSeconds)))
            .Subscribe(_ => SetRootActive(false));
    }

    private void SetRootActive(bool active)
    {
        if (root != null)
        {
            root.SetActive(active);
        }
    }
}
