using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(Rigidbody))]
public class SmallRockAttackController : MonoBehaviour
{
    [SerializeField]
    private VisualEffect rockEffect;
    [SerializeField]
    private GameObject warningSphere;
    [SerializeField]
    private CapsuleCollider damageHitbox;
    [SerializeField]
    private CapsuleCollider solidCollider;
    private AttackAudioController attackAudio;
    private float warningDuration;
    private float damageLifetime;
    private float colliderLifetime;
    private float cleanupDelay;
    private int damage;
    private bool isConfigured;
    private readonly HashSet<PlayerHealth> damagedPlayers = new HashSet<PlayerHealth>();
    public bool IsDamaging => damageHitbox != null && damageHitbox.enabled;

    private void Awake()
    {
        attackAudio = GetComponent<AttackAudioController>();
        if (rockEffect == null || warningSphere == null || damageHitbox == null || solidCollider == null)
        {
            Debug.LogError("Assign the rock effect, warning sphere, and both capsule colliders.", this);
            enabled = false;
            return;
        }

        rockEffect.initialEventName = "ManualStart";
        rockEffect.gameObject.SetActive(false);
        damageHitbox.enabled = false;
        solidCollider.enabled = false;
        warningSphere.SetActive(false);
    }

    public void Configure(SmallRockAttackPreset preset)
    {
        isConfigured = true;
        warningDuration = preset.WarningDuration;
        damageLifetime = preset.DamageLifetime;
        colliderLifetime = preset.ColliderLifetime;
        cleanupDelay = preset.CleanupDelay;
        damage = preset.Damage;
    }

    private IEnumerator Start()
    {
        if (!isConfigured)
        {
            Debug.LogError("Spawn small rocks through AttackPattern1 with a preset.", this);
            yield break;
        }

        warningSphere.transform.localScale = Vector3.zero; // Weird bug where the first frame shows the full size of the sphere, even though the animator starts it at 0, keep this to fix
        warningSphere.SetActive(true);
        yield return new WaitForSeconds(warningDuration);

        warningSphere.SetActive(false);
        rockEffect.gameObject.SetActive(true);
        rockEffect.Reinit();
        rockEffect.Play();
        if (attackAudio != null)
        {
            attackAudio.PlayAttack(Mathf.Max(damageLifetime, colliderLifetime) + cleanupDelay);
        }
        damageHitbox.enabled = true;
        solidCollider.enabled = true;

        yield return new WaitForSeconds(damageLifetime);
        damageHitbox.enabled = false;

        yield return new WaitForSeconds(Mathf.Max(0f, colliderLifetime - damageLifetime));
        solidCollider.enabled = false;

        yield return new WaitForSeconds(cleanupDelay);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider other)
    {
        if (!IsDamaging || damage <= 0)
        {
            return;
        }

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health != null && health.currentHealth > 0 && damagedPlayers.Add(health))
        {
            health.TakeDamage(damage);
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (attackAudio != null)
        {
            attackAudio.StopAttack();
        }
        if (damageHitbox != null)
        {
            damageHitbox.enabled = false;
        }

        if (solidCollider != null)
        {
            solidCollider.enabled = false;
        }

        if (warningSphere != null)
        {
            warningSphere.SetActive(false);
        }

        if (rockEffect != null)
        {
            rockEffect.Stop();
            rockEffect.gameObject.SetActive(false);
        }
    }
}
