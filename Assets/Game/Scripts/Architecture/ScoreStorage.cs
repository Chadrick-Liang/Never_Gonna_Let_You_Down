using System;
using UnityEngine;

public static class ScoreStorage
{
    private const string LastScoreKey = "LastScore";
    private const string HighScoreKey = "HighScore";
    private const string LastOutcomeKey = "LastOutcome";

    public static int LastScore => PlayerPrefs.GetInt(LastScoreKey, 0);
    public static int HighScore => PlayerPrefs.GetInt(HighScoreKey, 0);
    public static RoundOutcome LastOutcome
    {
        get
        {
            int storedValue = PlayerPrefs.GetInt(LastOutcomeKey, (int)RoundOutcome.None);
            return Enum.IsDefined(typeof(RoundOutcome), storedValue)
                ? (RoundOutcome)storedValue
                : RoundOutcome.None;
        }
    }

    public static void RecordCompletedRound(int score, RoundOutcome outcome)
    {
        PlayerPrefs.SetInt(LastScoreKey, score);
        PlayerPrefs.SetInt(LastOutcomeKey, (int)outcome);

        if (score > HighScore)
            PlayerPrefs.SetInt(HighScoreKey, score);

        PlayerPrefs.Save();
    }
}
