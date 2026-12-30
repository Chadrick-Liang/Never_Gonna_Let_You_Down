using UnityEngine;
using UnityEngine.Events;

public sealed class VoidGameEventListener : MonoBehaviour, IGameEventListener<VoidValue>
{
    [SerializeField] private VoidGameEvent gameEvent;
    [SerializeField] private UnityEvent response = new UnityEvent();

    public UnityEvent Response => response;

    private void OnEnable()
    {
        if (gameEvent != null) gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent != null) gameEvent.UnregisterListener(this);
    }

    public void OnEventRaised(VoidValue value) => response.Invoke();
}
