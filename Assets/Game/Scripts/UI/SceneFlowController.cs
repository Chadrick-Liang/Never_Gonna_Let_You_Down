using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneFlowController : MonoBehaviour
{
    public const string StartMenuScene = "StartMenu";
    public const string IntroductionScene = "Introduction";
    public const string GameplayScene = "VipRescue";
    public const string ResultsScene = "Results";

    public void OpenIntroduction() => LoadScene(IntroductionScene);
    public void OpenGameplay() => LoadScene(GameplayScene);
    public void OpenStartMenu() => LoadScene(StartMenuScene);

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
