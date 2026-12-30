using UnityEngine;

public enum FallingItemKind
{
    Positive,
    Negative,
    Champagne
}

[CreateAssetMenu(menuName = "VIP Game/Configuration/Falling Item")]
public sealed class FallingItemDefinition : ScriptableObject
{
    public FallingItemKind kind;
    [Min(1)] public int amount = 10;
    [Min(0.1f)] public float fallSpeed = 3.5f;
    public Color placeholderColor = Color.white;
    public IntGameEvent collectedEvent;
    public VoidGameEvent collectSoundRequested;
    public VoidGameEvent impactSoundRequested;
    public RuntimeAnimatorController shatterController;
    [Min(0.1f)] public float shatterDuration = 1f;

    public void Apply() => collectedEvent.Raise(amount);
    public void RequestCollectSound() => collectSoundRequested?.Raise();
    public void RequestImpactSound() => impactSoundRequested?.Raise();
}
