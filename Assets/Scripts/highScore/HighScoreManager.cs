using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class HighScoreEntry
{
    public string name;
    public int score;
}

[System.Serializable]
public class HighScoreWrapper  // <- PUBLIC, không private!
{
    public List<HighScoreEntry> highScores;
    
    public HighScoreWrapper(List<HighScoreEntry> highScores)
    {
        this.highScores = highScores;
    }
}

public static class HighScoreManager
{
    private const string HIGH_SCORES_KEY = "HighScores";
    private static List<HighScoreEntry> scores = new List<HighScoreEntry>();
    
    static HighScoreManager()
    {
        LoadScores();
    }
    
    public static List<HighScoreEntry> GetTopHighScores(int count = 5)
    {
        var sortedScores = scores.OrderByDescending(x => x.score).ToList();
        return sortedScores.Take(count).ToList();
    }
    
    public static List<HighScoreEntry> GetHighScores()
    {
        return GetTopHighScores(5);
    }
    
    public static bool IsHighScore(int score, int topCount = 5)
    {
        var topScores = GetTopHighScores(topCount);
        if (topScores.Count < topCount) return true;
        int lowestTopScore = topScores[topCount - 1].score;
        return score > lowestTopScore;
    }
    
    public static void AddHighScore(int score, string name)
    {
        if (string.IsNullOrEmpty(name)) name = "PLAYER";
        if (name.Length > 10) name = name.Substring(0, 10);
        
        scores.Add(new HighScoreEntry { name = name, score = score });
        scores = scores.OrderByDescending(x => x.score).Take(5).ToList();
        SaveScores();
    }
    
    public static int GetBestScore()
    {
        var topScores = GetTopHighScores(1);
        return topScores.Count > 0 ? topScores[0].score : 0;
    }
    
    public static void ClearHighScores()
    {
        scores.Clear();
        PlayerPrefs.DeleteKey(HIGH_SCORES_KEY);
        PlayerPrefs.Save();
    }
    
    private static void SaveScores()
    {
        if (scores.Count == 0)
        {
            PlayerPrefs.DeleteKey(HIGH_SCORES_KEY);
        }
        else
        {
            string json = JsonUtility.ToJson(new HighScoreWrapper(scores));
            PlayerPrefs.SetString(HIGH_SCORES_KEY, json);
        }
        PlayerPrefs.Save();
    }
    
    private static void LoadScores()
    {
        if (PlayerPrefs.HasKey(HIGH_SCORES_KEY))
        {
            string json = PlayerPrefs.GetString(HIGH_SCORES_KEY);
            HighScoreWrapper wrapper = JsonUtility.FromJson<HighScoreWrapper>(json);
            scores = wrapper.highScores;
        }
    }
}
