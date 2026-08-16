using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TitleManager : MonoBehaviour
{
    public GameObject RankingPanel;
    public GameObject Panel1;
    public GameObject Panel2;

    async void Start()
    {
        RankingPanel.SetActive(false);
        Panel1.SetActive(false);
        Panel2.SetActive(false);
        await FadeManager.Instance.FadeOut(Color.white);
    }

    public async void RankOn()
    {
        await FadeManager.Instance.FadeIn(Color.white);
        RankingPanel.SetActive(true);
        await FadeManager.Instance.FadeOut(Color.white);
    }

    public async void RankOff()
    {
        await FadeManager.Instance.FadeIn(Color.white);
        RankingPanel.SetActive(false);
        await FadeManager.Instance.FadeOut(Color.white);
    }

    public void Start1()
    {
        Panel1.SetActive(true);
    }

    public void Start2()
    {
        Panel2.SetActive(true);
    }

    public async void Start3()
    {
        await FadeManager.Instance.SwitchScene(Color.white, "GameScene");
    }


}
