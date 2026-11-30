
using UnityEngine;
using System.Collections;

public class LaserAttackController : MonoBehaviour
{
    [Header("References")]
    public Transform laserOrigin;
    public ParticleSystem laserBeam;

    [Header("Attack Settings")]
    private float startAngle;
    private float endAngle;
    private float sweepDuration;
    private float chargeTime;

    [Header("Damage Settings")]
    private int damage;
    private float laserRange;
    private float laserRadius;
    private float damageInterval;
    [SerializeField]
    private LayerMask playerLayer;

    private AttackAudioController attackAudio;
    private bool isAttacking = false;
    private Quaternion originalRotation;
    private float nextDamageTime;

    public bool IsAttacking => isAttacking;

    private void Awake()
    {
        attackAudio = GetComponent<AttackAudioController>();
        if (laserBeam == null)
        {
            if (enabled)
            {
                Debug.LogError("Assign the laser beam.", this);
            }

            enabled = false;
            return;
        }

        originalRotation = laserBeam.transform.localRotation;

        laserBeam.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }

    public void TriggerAttack(LaserAttackPreset preset)
    {
        if (isAttacking)
        {
            Debug.Log("Laser is already attacking.");
            return;
        }

        if (laserBeam == null)
        {
            Debug.LogError("Laser Beam is not assigned!");
            return;
        }

        startAngle = preset.StartAngle;
        endAngle = preset.EndAngle;
        sweepDuration = preset.SweepDuration;
        chargeTime = preset.ChargeTime;
        damage = preset.Damage;
        laserRange = preset.LaserRange;
        laserRadius = preset.LaserRadius;
        damageInterval = preset.DamageInterval;
        StartCoroutine(SweepLaser());
    }

    IEnumerator SweepLaser()
    {
        isAttacking = true;

        // Randomly select direction
        bool reverseDirection = Random.value < 0.5f;

        float fromAngle = reverseDirection ? endAngle : startAngle;
        float toAngle = reverseDirection ? startAngle : endAngle;

        Debug.Log(reverseDirection
            ? "Laser started: Right to Left"
            : "Laser started: Left to Right");

        // Reset particles before starting
        laserBeam.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        laserBeam.Clear(true);

        // Set starting rotation
        laserBeam.transform.localRotation =
            originalRotation *
            Quaternion.Euler(0, fromAngle, 0);

        yield return new WaitForSeconds(chargeTime);

        // Start the laser
        laserBeam.Play(true);
        if (attackAudio != null)
        {
            attackAudio.PlayAttack(sweepDuration);
        }

        float elapsedTime = 0f;
        nextDamageTime = Time.time;

        while (elapsedTime < sweepDuration)
        {
            float progress = Mathf.Clamp01(
                elapsedTime / sweepDuration
            );

            float currentAngle = Mathf.Lerp(
                fromAngle,
                toAngle,
                progress
            );

            laserBeam.transform.localRotation =
                originalRotation *
                Quaternion.Euler(0, currentAngle, 0);

            DetectDamage();

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        if (attackAudio != null)
        {
            attackAudio.StopAttack();
        }

        // Stop and clear particles
        laserBeam.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        laserBeam.Clear(true);

        // Restore original rotation
        laserBeam.transform.localRotation = originalRotation;

        // Allow another attack
        isAttacking = false;

        Debug.Log("Laser finished. Ready for next attack.");
    }

    Vector3 GetLaserStart()
    {
        return laserBeam.transform.TransformPoint(
            laserBeam.shape.position
        );
    }

    Vector3 GetLaserDirection()
    {
        Quaternion shapeRotation =
            Quaternion.Euler(laserBeam.shape.rotation);

        return laserBeam.transform.TransformDirection(
            shapeRotation * Vector3.forward
        ).normalized;
    }

    void DetectDamage()
    {
        if (Time.time < nextDamageTime)
            return;

        Vector3 start = GetLaserStart();
        Vector3 direction = GetLaserDirection();

        Collider[] hits = Physics.OverlapCapsule(
            start,
            start + direction * laserRange,
            laserRadius,
            playerLayer,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider hit in hits)
        {
            PlayerHealth playerHealth =
                hit.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);

                nextDamageTime = Time.time + damageInterval;

                Debug.Log("Laser hit player!");

                break;
            }
        }
    }

    public void StopAttack()
    {
        if (attackAudio != null)
        {
            attackAudio.StopAttack();
        }
        StopAllCoroutines();
        isAttacking = false;
        if (laserBeam != null)
        {
            laserBeam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            laserBeam.transform.localRotation = originalRotation;
        }
    }

    private void OnDisable()
    {
        StopAttack();
    }

    void OnDrawGizmosSelected()
    {
        if (laserBeam == null)
            return;

        Vector3 start = GetLaserStart();
        Vector3 direction = GetLaserDirection();
        Vector3 end = start + direction * laserRange;

        Gizmos.color = Color.magenta;

        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(start, laserRadius);
        Gizmos.DrawWireSphere(end, laserRadius);

        Vector3 right =
            Vector3.Cross(Vector3.up, direction).normalized
            * laserRadius;

        Vector3 up =
            Vector3.Cross(direction, right).normalized
            * laserRadius;

        Gizmos.DrawLine(start + right, end + right);
        Gizmos.DrawLine(start - right, end - right);

        Gizmos.DrawLine(start + up, end + up);
        Gizmos.DrawLine(start - up, end - up);
    }
}
