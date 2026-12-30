using UnityEngine;
using UnityEngine.Events;

public sealed class FloatGameEventListener : MonoBehaviour, IGameEventListener<float>
{
    [SerializeField] private FloatGameEvent gameEvent;
    [SerializeField] private UnityEvent<float> response = new UnityEvent<float>();

    public UnityEvent<float> Response => response;

    //every time event is raised
    private void OnEnable()
    {
        if (gameEvent != null) gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent != null) gameEvent.UnregisterListener(this);
    }

    public void OnEventRaised(float value) => response.Invoke(value); //fire the response event in the respone panel
}
