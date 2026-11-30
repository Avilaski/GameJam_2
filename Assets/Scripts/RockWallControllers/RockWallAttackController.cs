using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(Rigidbody))]
public class RockWallAttackController : MonoBehaviour
{
    [SerializeField]
    private VisualEffect rockEffect;
    [SerializeField]
    private BoxCollider damageHitbox;
    [SerializeField]
    private BoxCollider solidCollider;
    [SerializeField]
    private GameObject warningBox;
    private float damageDelay;
    private float damageLifetime;
    private float colliderDelay;
    private float colliderLifetime;
    private bool automaticLifetime;
    private float manualLifetime;
    private float lifetimePadding;
    private float elapsed;
    private bool isPlaying;
    private int damage;
    private readonly HashSet<PlayerHealth> damagedPlayers = new HashSet<PlayerHealth>();
    public bool IsDamaging => damageHitbox != null && damageHitbox.enabled;
    public BoxCollider DamageHitbox => damageHitbox;

    private void Awake()
    {
        if (rockEffect == null || damageHitbox == null || solidCollider == null)
        {
            Debug.LogError("Assign the wall effect and both box colliders.", this);
            enabled = false;
            return;
        }

        rockEffect.initialEventName = "ManualStart";
        rockEffect.gameObject.SetActive(false);
        damageHitbox.enabled = false;
        solidCollider.enabled = false;
        if (warningBox != null)
        {
            warningBox.SetActive(false);
        }
    }

    public void BeginAttack(float travelDuration, RockWallAttackPreset preset)
    {
        if (!enabled || rockEffect == null || damageHitbox == null || solidCollider == null)
        {
            return;
        }

        damageDelay = preset.DamageDelay;
        damageLifetime = preset.DamageLifetime;
        colliderDelay = preset.ColliderDelay;
        colliderLifetime = preset.ColliderLifetime;
        automaticLifetime = preset.AutomaticLifetime;
        manualLifetime = preset.ManualLifetime;
        lifetimePadding = preset.LifetimePadding;
        damage = preset.Damage;
        elapsed = 0f;
        damagedPlayers.Clear();
        isPlaying = true;
        rockEffect.gameObject.SetActive(true);
        if (rockEffect.HasFloat("Lifetime"))
        {
            rockEffect.SetFloat("Lifetime", automaticLifetime ? travelDuration + lifetimePadding : manualLifetime);
        }

        rockEffect.Reinit();
        rockEffect.Play();
        UpdateColliders();
    }

    private void FixedUpdate()
    {
        if (isPlaying)
        {
            elapsed += Time.fixedDeltaTime;
            UpdateColliders();
        }
    }

    private void UpdateColliders()
    {
        damageHitbox.enabled = elapsed >= damageDelay && elapsed < damageDelay + damageLifetime;
        solidCollider.enabled = elapsed >= colliderDelay && elapsed < colliderDelay + colliderLifetime;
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
        isPlaying = false;
        if (damageHitbox != null)
        {
            damageHitbox.enabled = false;
        }

        if (solidCollider != null)
        {
            solidCollider.enabled = false;
        }

        if (rockEffect != null)
        {
            rockEffect.Stop();
            rockEffect.gameObject.SetActive(false);
        }
    }
}
