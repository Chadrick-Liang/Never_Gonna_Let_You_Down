using UnityEngine;
using UnityEngine.Events;

public sealed class IntGameEventListener : MonoBehaviour, IGameEventListener<int>
{
    [SerializeField] private IntGameEvent gameEvent;
    [SerializeField] private UnityEvent<int> response = new UnityEvent<int>();

    public UnityEvent<int> Response => response;

    private void OnEnable()
    {
        if (gameEvent != null) gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent != null) gameEvent.UnregisterListener(this);
    }

    public void OnEventRaised(int value) => response.Invoke(value);
}
