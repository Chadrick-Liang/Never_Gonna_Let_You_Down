using System;
using UnityEngine;

[Serializable]
public struct VoidValue { }

[CreateAssetMenu(menuName = "VIP Game/Events/Void Event")]
public sealed class VoidGameEvent : GameEvent<VoidValue>
{
    public void Raise()
    {
        Raise(new VoidValue());
    }
}
