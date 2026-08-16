using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class TreasureCollectionUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Transform contentRoot;
    [SerializeField] private GameObject treasureIconPrefab;

    private IDisposable obtainedSubscription;
    private IDisposable stateSubscription;

    private void OnEnable()
    {
        BindToGameManager();
    }

    private void OnDisable()
    {
        obtainedSubscription?.Dispose();
        stateSubscription?.Dispose();
    }

    private void BindToGameManager()
    {
        obtainedSubscription?.Dispose();
        stateSubscription?.Dispose();

        var gameManager = GameManager.Instance ?? FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            return;
        }

        obtainedSubscription = gameManager.ObtainedTreasures
            .ObserveAdd()
            .Subscribe(addEvent => AddTreasureIcon(addEvent.Value))
            .AddTo(this);

        stateSubscription = gameManager.State
            .Subscribe(state =>
            {
                if (state == GameManager.GameState.Playing)
                {
                    ClearIcons();
                    return;
                }

                RefreshCurrentIcons(gameManager);
            })
            .AddTo(this);

        if (gameManager.State.Value == GameManager.GameState.Playing)
        {
            ClearIcons();
            return;
        }

        RefreshCurrentIcons(gameManager);
    }

    private void RefreshCurrentIcons(GameManager gameManager)
    {
        if (gameManager == null)
        {
            return;
        }

        foreach (itemEffect effect in gameManager.ObtainedTreasures)
        {
            AddTreasureIcon(effect);
        }
    }

    private void AddTreasureIcon(itemEffect effect)
    {
        if (effect == null || contentRoot == null || treasureIconPrefab == null)
        {
            return;
        }

        GameObject icon = Instantiate(treasureIconPrefab, contentRoot);

        Image image = icon.GetComponent<Image>();
        if (image == null)
        {
            image = icon.GetComponentInChildren<Image>();
        }

        if (image != null)
        {
            image.sprite = effect.TreasureSprite;
            image.enabled = effect.TreasureSprite != null;
        }

        Text text = icon.GetComponentInChildren<Text>();
        if (text != null)
        {
            text.text = effect.TreasureName;
        }
    }

    private void ClearIcons()
    {
        if (contentRoot == null)
        {
            return;
        }

        for (int i = contentRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(contentRoot.GetChild(i).gameObject);
        }
    }
}
