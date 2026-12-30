using TMPro;
using UnityEngine;

public sealed class GameHud : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text heartsText;
    [SerializeField] private TMP_Text timerText;

    public void SetScore(int value) => scoreText.text = $"Assets: {AssetValueFormatter.Format(value)}";
    public void SetHearts(int value) => heartsText.text = $"Hearts: {value}";
    public void SetTime(float value) => timerText.text = $"Time: {Mathf.CeilToInt(value)}";
}
