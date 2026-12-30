using System.Collections;
using TMPro;
using UnityEngine;

public sealed class IntroductionSequence : MonoBehaviour
{
    [TextArea(3, 6)]
    [SerializeField] private string situationText;

    [TextArea(3, 6)]
    [SerializeField] private string controlsText;

    [SerializeField] private TMP_Text messageText;
    [SerializeField] private CanvasGroup messageCanvasGroup;
    [SerializeField] private SceneFlowController sceneFlow;
    [SerializeField, Min(0f)] private float fadeDuration = 1f;
    [SerializeField, Min(0f)] private float readingDuration = 4f;

    private IEnumerator Start()
    {
        Time.timeScale = 1f;
        messageCanvasGroup.alpha = 0f;

        yield return ShowMessage(situationText);
        yield return ShowMessage(controlsText);

        sceneFlow.OpenGameplay();
    }

    private IEnumerator ShowMessage(string message)
    {
        messageText.text = message;
        yield return Fade(0f, 1f);
        yield return new WaitForSecondsRealtime(readingDuration);
        yield return Fade(1f, 0f);
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        if (fadeDuration <= 0f)
        {
            messageCanvasGroup.alpha = endAlpha;
            yield break;
        }

        float elapsed = 0f;
        messageCanvasGroup.alpha = startAlpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            messageCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            yield return null;
        }

        messageCanvasGroup.alpha = endAlpha;
    }
}
