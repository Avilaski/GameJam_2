
using UnityEngine;
using System.Collections;

public class BossAttackController : MonoBehaviour
{
    [Header("Attack References")]
    public LaserAttack laserAttack;
    public SystemErrorAttack systemErrorAttack;

    [Header("Attack Timing")]
    public float initialDelay = 3f;
    public float minCooldown = 3f;
    public float maxCooldown = 6f;

    [Header("Attack Settings")]
    public bool automaticAttacks = true;
    public bool allowMultipleAttacks = true;

    [Range(0f, 1f)]
    public float combinedAttackChance = 0.2f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            if (automaticAttacks)
            {
                SelectRandomAttack();
            }

            yield return new WaitForSeconds(
                Random.Range(minCooldown, maxCooldown)
            );
        }
    }

    public void SelectRandomAttack()
    {
        bool laserAvailable = !laserAttack.IsAttacking;
        bool errorAvailable = !systemErrorAttack.IsAttacking;

        // Prevent simultaneous attacks if disabled
        if (!allowMultipleAttacks)
        {
            if (!laserAvailable || !errorAvailable)
                return;
        }

        // Both attacks are available
        if (laserAvailable && errorAvailable)
        {
            // Chance to perform both attacks
            if (allowMultipleAttacks &&
                Random.value < combinedAttackChance)
            {
                laserAttack.TriggerAttack();
                systemErrorAttack.TriggerAttack();

                Debug.Log("Boss: Combined Attack");
                return;
            }

            // Randomly choose one attack
            int attack = Random.Range(0, 2);

            if (attack == 0)
            {
                laserAttack.TriggerAttack();
                Debug.Log("Boss: Laser Attack");
            }
            else
            {
                systemErrorAttack.TriggerAttack();
                Debug.Log("Boss: System Error Attack");
            }
        }
        else if (allowMultipleAttacks)
        {
            // Allow another attack while one is active
            if (laserAvailable)
            {
                laserAttack.TriggerAttack();
                Debug.Log("Boss: Laser Attack");
            }
            else if (errorAvailable)
            {
                systemErrorAttack.TriggerAttack();
                Debug.Log("Boss: System Error Attack");
            }
        }
    }
}
