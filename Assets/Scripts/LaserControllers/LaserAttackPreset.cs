using UnityEngine;

[CreateAssetMenu(fileName = "LaserAttackPreset", menuName = "Boss Attacks/Laser Preset")]
public class LaserAttackPreset : BossAttackPreset
{
    [SerializeField]
    private float startAngle = -60f;
    [SerializeField]
    private float endAngle = 60f;
    [SerializeField, Min(0.01f)]
    private float sweepDuration = 10f;
    [SerializeField, Min(0f)]
    private float chargeTime;
    [SerializeField, Min(0)]
    private int damage = 10;
    [SerializeField, Min(0f)]
    private float laserRange = 65f;
    [SerializeField, Min(0f)]
    private float laserRadius = 1f;
    [SerializeField, Min(0.01f)]
    private float damageInterval = 0.5f;
    public float StartAngle => startAngle;
    public float EndAngle => endAngle;
    public float SweepDuration => sweepDuration;
    public float ChargeTime => chargeTime;
    public int Damage => damage;
    public float LaserRange => laserRange;
    public float LaserRadius => laserRadius;
    public float DamageInterval => damageInterval;
}
