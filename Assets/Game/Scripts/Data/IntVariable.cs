using UnityEngine;

[CreateAssetMenu(menuName = "VIP Game/Variables/Int Variable")]
public sealed class IntVariable : ScriptableObject
{
    [SerializeField] private int initialValue; //starting value
    [SerializeField] private int runtimeValue; //value as the game is running

    public int Value => runtimeValue;

    public void SetValue(int value) => runtimeValue = value;
    public void ApplyChange(int amount) => runtimeValue += amount;
    public void ResetValue() => runtimeValue = initialValue;
}
