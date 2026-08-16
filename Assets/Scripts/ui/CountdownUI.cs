using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class CountDownUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image countDownImage;

    [Header("Sprites")]
    [SerializeField] private Sprite threeSprite;
    [SerializeField] private Sprite twoSprite;
    [SerializeField] private Sprite oneSprite;
    [SerializeField] private Sprite startSprite;

    private void Start()
    {
        StartCountDown().Forget();
    }

    private async UniTask StartCountDown()
    {
        countDownImage.gameObject.SetActive(true);

        // 3
        countDownImage.sprite = threeSprite;
        await UniTask.Delay(TimeSpan.FromSeconds(1));

        // 2
        countDownImage.sprite = twoSprite;
        await UniTask.Delay(TimeSpan.FromSeconds(1));

        // 1
        countDownImage.sprite = oneSprite;
        await UniTask.Delay(TimeSpan.FromSeconds(1));

        // START!
        countDownImage.sprite = startSprite;
        RectTransform rect = countDownImage.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(1100f, 1100f);
        await UniTask.Delay(TimeSpan.FromSeconds(1));

        countDownImage.gameObject.SetActive(false);
    }
}