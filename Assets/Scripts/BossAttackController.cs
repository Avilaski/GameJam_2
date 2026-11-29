
using UnityEngine;
using System.Collections;

public class BossAttackController : MonoBehaviour
{
    [Header("Attack References")]
    public LaserAttack laserAttack;
    public SystemErrorPopupSpawner popupSpawner;

    [Header("Attack Timing")]
    public float initialDelay = 5f;
    public float minCooldown = 50f;
    public float maxCooldown = 80f;

    [Header("Attack Settings")]
    public bool automaticAttacks = true;
    public bool allowMultipleAttacks = false;

    [Range(0f, 1f)]
    public float combinedAttackChance = 0f;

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
        bool popupAvailable = popupSpawner != null;

        // Prevent simultaneous attacks if disabled
        if (!allowMultipleAttacks)
        {
            if (!laserAvailable || !popupAvailable)
                return;
        }

        // Both attacks are available
        if (laserAvailable && popupAvailable)
        {
            // Chance to perform both attacks
            if (allowMultipleAttacks &&
                Random.value < combinedAttackChance)
            {
                laserAttack.TriggerAttack();
                popupSpawner.TriggerPopupAttack();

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
                popupSpawner.TriggerPopupAttack();
                Debug.Log("Boss: Multiple System Error Attack");
            }
        }
        else if (allowMultipleAttacks)
        {
            if (laserAvailable)
            {
                laserAttack.TriggerAttack();
                Debug.Log("Boss: Laser Attack");
            }
            else if (popupAvailable)
            {
                popupSpawner.TriggerPopupAttack();
                Debug.Log("Boss: Multiple System Error Attack");
            }
        }
    }

}
