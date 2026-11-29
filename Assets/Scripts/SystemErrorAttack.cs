
using UnityEngine;
using UnityEngine.InputSystem;

public class SystemErrorAttack : MonoBehaviour
{
    [Header("References")]
    public GameObject errorPopup;
    public PlayerMovement playerMovement;

    [Header("Attack Settings")]
    public bool enableTestKey = true;

    private bool isAttackActive = false;
    public bool IsAttacking => isAttackActive;
    private bool previousMovementState;

    void Start()
    {
        if (errorPopup != null)
        {
            errorPopup.SetActive(false);
        }
    }

    void Update()
    {
        // Temporary key for testing
        if (enableTestKey && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                TriggerAttack();
            }
        }
    }

    public void TriggerAttack()
    {
        Debug.Log("INITIAL SYSTEM ERROR ATTACK TRIGGERED");

        // Prevent overlapping attacks
        if (isAttackActive)
            return;

        isAttackActive = true;

        // Show the error window
        errorPopup.SetActive(true);

        // Disable player movement
        previousMovementState = playerMovement.enabled;
        playerMovement.enabled = false;

        // Allow the player to click the button
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseError()
    {
        if (!isAttackActive)
            return;

        // Hide the error window
        errorPopup.SetActive(false);

        // Restore player movement
        playerMovement.enabled = previousMovementState;

        isAttackActive = false;
    }
}
