using UnityEngine;

public class AttackPattern3 : MonoBehaviour
{
    [SerializeField]
    private LaserAttackPreset defaultPreset;
    [SerializeField]
    private LaserAttackController laserAttack;
    public bool IsPlaying => laserAttack != null && laserAttack.IsAttacking;
    public bool IsReady => laserAttack != null && laserAttack.isActiveAndEnabled;

    [ContextMenu("Play Pattern")]
    public void PlayPattern()
    {
        PlayPattern(defaultPreset);
    }

    public void PlayPattern(LaserAttackPreset preset)
    {
        if (!Application.isPlaying || IsPlaying || preset == null)
        {
            return;
        }

        if (!IsReady)
        {
            Debug.LogError("Assign an enabled laser attack controller.", this);
            return;
        }

        laserAttack.TriggerAttack(preset);
    }

    public void StopPattern()
    {
        if (laserAttack != null)
        {
            laserAttack.StopAttack();
        }
    }

    private void OnDisable()
    {
        StopPattern();
    }
}
