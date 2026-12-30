using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class RoundResultsLoader : MonoBehaviour
{
    [SerializeField] private IntVariable score;
    [SerializeField] private GameSession gameSession;

    private bool resultsRequested;

    public void RequestResults()
    {
        resultsRequested = true;
    }

    private void LateUpdate()
    {
        if (!resultsRequested) return;

        resultsRequested = false;
        ScoreStorage.RecordCompletedRound(score.Value, gameSession.CurrentOutcome);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneFlowController.ResultsScene);
    }
}
