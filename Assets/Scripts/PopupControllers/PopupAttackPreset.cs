using UnityEngine;

[CreateAssetMenu(fileName = "PopupAttackPreset", menuName = "Boss Attacks/Popup Preset")]
public class PopupAttackPreset : BossAttackPreset
{
    [SerializeField, Min(1)]
    private int popupCount = 4;
    [SerializeField, Min(0f)]
    private float spawnInterval = 2.5f;
    [SerializeField, Min(0f)]
    private float minPopupDistance = 1000f;
    public int PopupCount => popupCount;
    public float SpawnInterval => spawnInterval;
    public float MinPopupDistance => minPopupDistance;
}
