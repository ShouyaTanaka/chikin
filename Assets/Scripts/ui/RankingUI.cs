using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class RankingUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Text[] rankTexts;

    private void Start()
    {
        RefreshRanking();
    }

    private void RefreshRanking()
    {
        if (rankTexts == null || rankTexts.Length == 0)
        {
            return;
        }

        List<int> scores = new List<int>();
        foreach (int score in RankingManager.Scores)
        {
            scores.Add(score);
        }

        for (int i = 0; i < rankTexts.Length; i++)
        {
            if (rankTexts[i] == null)
            {
                continue;
            }

            if (i < scores.Count)
            {
                rankTexts[i].text = (i + 1) + ". " + scores[i];
            }
            else
            {
                rankTexts[i].text = (i + 1) + ". ---";
            }
        }
    }
}
