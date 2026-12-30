using UnityEngine;

public sealed class RestartButton : MonoBehaviour
{
    [SerializeField] private VoidGameEvent restartRequested;

    public void RequestRestart() => restartRequested.Raise();
}
