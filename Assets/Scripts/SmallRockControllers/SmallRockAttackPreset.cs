using UnityEngine;

[CreateAssetMenu(fileName = "SmallRockPreset", menuName = "Boss Attacks/Small Rock Preset")]
public class SmallRockAttackPreset : BossAttackPreset
{
    [SerializeField, Min(1)]
    private int rockCount = 8;
    [SerializeField, Min(0f)]
    private float spawnInterval = 0.35f;
    [SerializeField, Min(0f)]
    private float minimumSpacing = 5f;
    [SerializeField, Min(0f)]
    private float edgeMargin = 3f;
    [SerializeField]
    private float heightOffset;
    [SerializeField, Min(0f)]
    private float warningDuration = 2f;
    [SerializeField, Min(0)]
    private int damage = 10;
    [SerializeField, Min(0f)]
    private float damageLifetime = 0.3f;
    [SerializeField, Min(0f)]
    private float colliderLifetime = 3f;
    [SerializeField, Min(0f)]
    private float cleanupDelay = 0.5f;
    public int RockCount => rockCount;
    public float SpawnInterval => spawnInterval;
    public float MinimumSpacing => minimumSpacing;
    public float EdgeMargin => edgeMargin;
    public float HeightOffset => heightOffset;
    public float WarningDuration => warningDuration;
    public int Damage => damage;
    public float DamageLifetime => damageLifetime;
    public float ColliderLifetime => colliderLifetime;
    public float CleanupDelay => cleanupDelay;
}
