using TMPro;
using UnityEngine;

public sealed class ResultsPresenter : MonoBehaviour
{
    [Header("Score labels")]
    [SerializeField] private TMP_Text currentScoreText;
    [SerializeField] private TMP_Text highScoreText;

    [Header("Assign when the final Results layout is ready")]
    [SerializeField] private TMP_Text outcomeTitleText;
    [SerializeField] private TMP_Text outcomeTitleShadowText;
    [SerializeField] private TMP_Text outcomeDescriptionText;
    [SerializeField] private UnityEngine.UI.Image outcomeImage;
    [SerializeField] private Sprite successImage;
    [SerializeField] private Sprite employerInjuredImage;
    [SerializeField] private Sprite bodyguardInjuredImage;
    [SerializeField] private Sprite insufficientAssetsImage;
    [SerializeField] private Color successTitleColor = new Color(0.29f, 0.75f, 0.43f, 1f);
    [SerializeField] private Color failureTitleColor = new Color(0.9f, 0.33f, 0.3f, 1f);

    private void Start()
    {
        currentScoreText.text = AssetValueFormatter.Format(ScoreStorage.LastScore);
        highScoreText.text = AssetValueFormatter.Format(ScoreStorage.HighScore);
        PresentOutcome(ScoreStorage.LastOutcome);
    }

    private void PresentOutcome(RoundOutcome outcome)
    {
        string title;
        string description;
        Sprite image;

        switch (outcome)
        {
            case RoundOutcome.Success:
                title = "SUCCESS!";
                description = "You managed to save several years' worth of your salary. Well done!";
                image = successImage;
                break;

            case RoundOutcome.EmployerInjured:
                title = "FAILURE";
                description = "You let your employer down. Literally.";
                image = employerInjuredImage;
                break;

            case RoundOutcome.BodyguardInjured:
                title = "FAILURE";
                description = "Guess you are gonna be out of commission for a while. Get it? Commission?";
                image = bodyguardInjuredImage;
                break;

            case RoundOutcome.InsufficientAssets:
                title = "FAILURE";
                description = "He survived, but now he may have to fly economy.";
                image = insufficientAssetsImage;
                break;

            default:
                title = "ROUND OVER";
                description = string.Empty;
                image = null;
                break;
        }

        if (outcomeTitleText != null)
        {
            outcomeTitleText.text = title;
            if (outcome == RoundOutcome.Success)
                outcomeTitleText.color = successTitleColor;
            else if (outcome == RoundOutcome.EmployerInjured
                || outcome == RoundOutcome.BodyguardInjured
                || outcome == RoundOutcome.InsufficientAssets)
                outcomeTitleText.color = failureTitleColor;
        }
        if (outcomeTitleShadowText != null) outcomeTitleShadowText.text = title;
        if (outcomeDescriptionText != null) outcomeDescriptionText.text = description;

        if (outcomeImage != null)
        {
            outcomeImage.sprite = image;
            outcomeImage.enabled = image != null;
        }
    }
}
