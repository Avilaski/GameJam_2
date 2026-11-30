using UnityEngine;

public abstract class BossAttackPreset : ScriptableObject
{
    [SerializeField, Min(0f)]
    private float cooldown = 3f;
    [SerializeField, Min(0f)]
    private float windupDuration;
    [SerializeField, Min(0f)]
    private float selectionWeight = 1f;
    public float Cooldown => cooldown;
    public float WindupDuration => windupDuration;
    public float SelectionWeight => selectionWeight;
}
