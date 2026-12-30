using UnityEngine;

[CreateAssetMenu(menuName = "VIP Game/State/Game Phase")]
public sealed class GamePhaseDefinition : ScriptableObject
{
    public string displayName;
    [Multiline] public string message;
    public bool isFinal;
    public bool pauseTime;
}
