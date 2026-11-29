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
    [SerializeField, Min(0f)]
    private float warningDuration = 2f;
    [SerializeField, Min(0f)]
    private float damageLifetime = 0.3f;
    [SerializeField, Min(0f)]
    private float colliderLifetime = 3f;
    [SerializeField, Min(0f)]
    private float cleanupDelay = 0.5f;
    public bool IsDamaging => damageHitbox != null && damageHitbox.enabled;

    private void Awake()
    {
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

    private IEnumerator Start()
    {
        warningSphere.transform.localScale = Vector3.zero; // Weird bug where the first frame shows the full size of the sphere, even though the animator starts it at 0, keep this to fix
        warningSphere.SetActive(true);
        yield return new WaitForSeconds(warningDuration);

        warningSphere.SetActive(false);
        rockEffect.gameObject.SetActive(true);
        rockEffect.Reinit();
        rockEffect.Play();
        damageHitbox.enabled = true;
        solidCollider.enabled = true;

        yield return new WaitForSeconds(damageLifetime);
        damageHitbox.enabled = false;

        yield return new WaitForSeconds(Mathf.Max(0f, colliderLifetime - damageLifetime));
        solidCollider.enabled = false;

        yield return new WaitForSeconds(cleanupDelay);
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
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
