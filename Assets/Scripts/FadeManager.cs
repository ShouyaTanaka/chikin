using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using UniTLib.Debug;

public class FadeManager : MonoBehaviour
{
    #region シングルトン化
    public static FadeManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // CanvasとImageを自動生成
        CreateFadePanel();
    }
    #endregion
    private GameObject FadePanel;

    private void CreateFadePanel()
    {
        // 既にFadePanelが存在する場合はスキップ
        if (FadePanel != null)
            return;

        // Canvasを生成
        GameObject canvasObject = new GameObject("FadeCanvas");
        canvasObject.transform.SetParent(transform);
        canvasObject.transform.localPosition = Vector3.zero;

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler canvasScaler = canvasObject.AddComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(1920, 1080);

        canvasObject.AddComponent<GraphicRaycaster>();

        // FadePanelをImageとして生成
        FadePanel = new GameObject("FadePanel");
        FadePanel.transform.SetParent(canvasObject.transform);
        FadePanel.transform.localPosition = Vector3.zero;

        RectTransform rectTransform = FadePanel.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        Image image = FadePanel.AddComponent<Image>();
        image.color = new Color(0, 0, 0, 0);

        UTLog.Log("Create Fade").Tag("Fade");
    }

    public async UniTask FadeIn(Color color)
    {
        FadePanel.SetActive(true);

        Image image = FadePanel.GetComponent<Image>();
        image.color = new Color(color.a, color.b, color.g, 0);

        UTLog.Log("FadeIn").Tag("Fade");

        await image.DOFade(1, 0.8f).ToUniTask();
    }

    public async UniTask FadeOut(Color color)
    {
        Image image = FadePanel.GetComponent<Image>();
        image.color = color;

        UTLog.Log("FadeOut").Tag("Fade");

        await image.DOFade(0, 0.8f).ToUniTask();

        FadePanel.SetActive(false);
    }

    public async UniTask SwitchScene(Color color, string scene)
    {
        await FadeIn(color);
        UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
        UTLog.Log("SwitchScene : " + scene).Tag("Fade");
        await FadeOut(color);
    }
}