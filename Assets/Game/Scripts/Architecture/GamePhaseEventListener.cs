using UnityEngine;
using UnityEngine.Events;
//for game phase event listener, send the entire game phase scriptable object
public sealed class GamePhaseEventListener : MonoBehaviour, IGameEventListener<GamePhaseDefinition>
{
    [SerializeField] private GamePhaseEvent gameEvent;
    [SerializeField] private UnityEvent<GamePhaseDefinition> response = new UnityEvent<GamePhaseDefinition>();

    public UnityEvent<GamePhaseDefinition> Response => response;

    private void OnEnable()
    {
        if (gameEvent != null) gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent != null) gameEvent.UnregisterListener(this);
    }

    public void OnEventRaised(GamePhaseDefinition value) => response.Invoke(value);
}
