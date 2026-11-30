using UnityEngine;

[CreateAssetMenu(fileName = "RockWallAttackPreset", menuName = "Boss Attacks/Rock Wall Preset")]
public class RockWallAttackPreset : BossAttackPreset
{
    [SerializeField, Min(1)]
    private int waveCount = 5;
    [SerializeField, Min(0f)]
    private float spawnInterval = 3f;
    [SerializeField, Min(0.01f)]
    private float movementSpeed = 5f;
    [SerializeField]
    private bool randomOrder = true;
    [SerializeField]
    private int[] layoutIndices = new int[0];
    [SerializeField, Min(0)]
    private int damage = 10;
    [SerializeField, Min(0f)]
    private float damageDelay;
    [SerializeField, Min(0f)]
    private float damageLifetime = 10f;
    [SerializeField, Min(0f)]
    private float colliderDelay;
    [SerializeField, Min(0f)]
    private float colliderLifetime = 10f;
    [SerializeField]
    private bool automaticLifetime = true;
    [SerializeField, Min(0.01f)]
    private float manualLifetime = 10f;
    [SerializeField, Min(0f)]
    private float lifetimePadding = 0.5f;
    public int WaveCount => waveCount;
    public float SpawnInterval => spawnInterval;
    public float MovementSpeed => movementSpeed;
    public bool RandomOrder => randomOrder;
    public int[] LayoutIndices => layoutIndices;
    public int Damage => damage;
    public float DamageDelay => damageDelay;
    public float DamageLifetime => damageLifetime;
    public float ColliderDelay => colliderDelay;
    public float ColliderLifetime => colliderLifetime;
    public bool AutomaticLifetime => automaticLifetime;
    public float ManualLifetime => manualLifetime;
    public float LifetimePadding => lifetimePadding;
}
