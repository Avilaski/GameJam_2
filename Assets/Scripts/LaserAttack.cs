
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class LaserAttack : MonoBehaviour
{
    [Header("References")]
    public Transform laserOrigin;
    public ParticleSystem laserBeam;

    [Header("Attack Settings")]
    public float startAngle = -60f;
    public float endAngle = 60f;
    public float sweepDuration = 3f;
    public float chargeTime = 1f;

    [Header("Damage Settings")]
    public int damage = 10;
    public float laserRange = 20f;
    public float laserRadius = 0.3f;
    public float damageInterval = 0.5f;
    public LayerMask playerLayer;

    [Header("Testing")]
    public bool enableTestKey = true;

    private bool isAttacking = false;
    private Quaternion originalRotation;
    private float nextDamageTime;

    public bool IsAttacking => isAttacking;

    void Start()
    {
        originalRotation = laserBeam.transform.localRotation;

        laserBeam.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }

    void Update()
    {
        if (enableTestKey && Keyboard.current != null)
        {
            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                TriggerAttack();
            }
        }
    }

    public void TriggerAttack()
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
