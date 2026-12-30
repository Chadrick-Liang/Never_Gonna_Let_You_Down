using System.Collections.Generic;
using UnityEngine;

public interface IGameEventListener<T>
{
    void OnEventRaised(T value);
} //contract interface, any listener class must have OnEventRaised()

public abstract class GameEvent<T> : ScriptableObject
{
    private readonly List<IGameEventListener<T>> listeners = new List<IGameEventListener<T>>(); //type placeholder T for event data of whichever type, so list of listeners of any type

    //notify all listeners
    public void Raise(T value)
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
            listeners[i].OnEventRaised(value);
    }

    public void RegisterListener(IGameEventListener<T> listener)
    {
        if (!listeners.Contains(listener))
            listeners.Add(listener);
    }

    public void UnregisterListener(IGameEventListener<T> listener)
    {
        listeners.Remove(listener);
    }
}
