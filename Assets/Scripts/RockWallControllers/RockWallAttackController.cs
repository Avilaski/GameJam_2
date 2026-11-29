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
    private float elapsed;
    private bool isPlaying;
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

    public void BeginAttack(float travelDuration)
    {
        if (!enabled || rockEffect == null || damageHitbox == null || solidCollider == null)
        {
            return;
        }

        elapsed = 0f;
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
