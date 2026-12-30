using TMPro;
using UnityEngine;

public sealed class StartMenuPresenter : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;

    private void Start()
    {
        highScoreText.text = AssetValueFormatter.Format(ScoreStorage.HighScore);
    }
}
