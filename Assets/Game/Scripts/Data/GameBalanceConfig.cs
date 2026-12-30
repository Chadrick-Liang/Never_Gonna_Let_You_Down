using UnityEngine;

[CreateAssetMenu(menuName = "VIP Game/Configuration/Game Balance")]
public sealed class GameBalanceConfig : ScriptableObject
{
    [Header("Round")]
    [Min(10f)] public float roundDuration = 60f;
    [Min(1)] public int startingHearts = 3;
    [Min(1)] public int targetScore = 300;

    [Header("Trampoline")]
    [Min(0.1f)] public float moveSpeed = 9f;
    public float minimumX = -7.5f;
    public float maximumX = 7.5f;
    [Range(0f, 0.9f)] public float centerBounceZone = 0.3f;
    [Min(0.1f)] public float upwardBounceSpeed = 11f;
    [Min(0f)] public float sidewaysBounceSpeed = 5f;

    [Header("Falling items")]
    [Min(0.2f)] public float spawnInterval = 1.15f;
    [Range(0f, 1f)] public float positiveItemChance = 0.65f;
    [Range(0f, 1f)] public float champagneItemChance = 0.12f;
    public float spawnMinimumX = -8f;
    public float spawnMaximumX = 8f;
    public float spawnHeight = 6.5f;

    [Header("Toxic champagne")]
    [Min(0.1f)] public float champagneSlowDuration = 6f;
    [Range(0.1f, 1f)] public float champagneMoveSpeedMultiplier = 0.6f;
    public Color champagneTint = new Color(1f, 0.25f, 0.8f, 1f);

    [Header("Damage feedback")]
    [Min(0.05f)] public float damageFlashDuration = 0.18f;
    public Color damageFlashColor = Color.red;
}
