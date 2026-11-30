using UnityEngine;

public class RockWallPatternController : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float distanceRemaining;
    public bool IsPlaying { get; private set; }

    public void BeginPattern(Vector3 travelDirection, float travelDistance, float movementSpeed, RockWallAttackPreset preset)
    {
        if (movementSpeed <= 0f || travelDistance <= 0f || travelDirection.sqrMagnitude < 0.001f)
        {
            Debug.LogError("Wall patterns require a direction, positive distance, and positive speed.", this);
            return;
        }

        direction = travelDirection.normalized;
        speed = movementSpeed;
        distanceRemaining = travelDistance;
        IsPlaying = true;
        AttackAudioController attackAudio = GetComponent<AttackAudioController>();
        if (attackAudio != null)
        {
            attackAudio.PlayAttack(travelDistance / movementSpeed);
        }
        foreach (RockWallAttackController wall in GetComponentsInChildren<RockWallAttackController>())
        {
            wall.BeginAttack(travelDistance / movementSpeed, preset);
        }
    }

    private void FixedUpdate()
    {
        if (!IsPlaying)
        {
            return;
        }

        float step = Mathf.Min(speed * Time.fixedDeltaTime, distanceRemaining);
        transform.position += direction * step;
        distanceRemaining -= step;
        if (distanceRemaining <= 0f)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    private void OnDisable()
    {
        IsPlaying = false;
    }
}
