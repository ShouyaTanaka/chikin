using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class RankingManager
{
    private const string RankingPlayerPrefsKey = "RankingScores";
    private const int DefaultRankingSize = 5;

    private static readonly List<int> ScoresCache = new List<int>();
    public static int MaxCount { get; private set; } = DefaultRankingSize;

    public static IReadOnlyList<int> Scores => ScoresCache;

    static RankingManager()
    {
        Load();
    }

    public static void SetMaxCount(int value)
    {
        MaxCount = Mathf.Max(1, value);
        Normalize();
    }

    public static void Load()
    {
        ScoresCache.Clear();

        string raw = PlayerPrefs.GetString(RankingPlayerPrefsKey, string.Empty);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return;
        }

        string[] tokens = raw.Split(',');
        foreach (string token in tokens)
        {
            if (int.TryParse(token, out int parsed))
            {
                ScoresCache.Add(Mathf.Max(0, parsed));
            }
        }

        Normalize();
    }

    public static void AddScore(int score)
    {
        ScoresCache.Add(Mathf.Max(0, score));
        Normalize();
        Save();
    }

    public static void Save()
    {
        string joined = string.Join(",", ScoresCache);
        PlayerPrefs.SetString(RankingPlayerPrefsKey, joined);
        PlayerPrefs.Save();
    }

    private static void Normalize()
    {
        List<int> normalized = ScoresCache
            .OrderByDescending(value => value)
            .Take(Mathf.Max(1, MaxCount))
            .ToList();

        ScoresCache.Clear();
        ScoresCache.AddRange(normalized);
    }
}
