
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System;

public class SystemErrorPopupSpawner : MonoBehaviour
{
    private GameObject popupPrefab;
    private RectTransform popupContainer;

    private int popupCount = 4;
    private float spawnInterval = 2.5f;
    private bool enableTestKey = true;

    private float minPopupDistance = 1000f;

    private bool isSpawning = false;
    private int activePopupCount = 0;

    private string[] errorTitles =
    {
        "SYSTEM ERROR",
        "CRITICAL WARNING",
        "FATAL ERROR",
        "SYSTEM NOTIFICATION",
        "SECURITY ALERT"
    };

    private string[] errorCodes =
    {
        "0x0004BOSS",
        "0x0000DEAD",
        "0x00404ERR",
        "0x0000GL1TCH",
        "0x0000HACK"
    };

    private string[] errorMessages =
    {
        "Unauthorized access detected.",
        "PLAYER.EXE has stopped responding.",
        "Your inputs are no longer being processed.",
        "Your game files are being modified.",
        "BOSS.EXE has taken control.",
        "Please do not resist. Resistance is futile."
    };

    void Start()
    {
        popupPrefab = Resources.Load<GameObject>(
            "Error Prefab/SystemErrorPanel"
        );

        GameObject containerObject =
            GameObject.Find("PopupContainer");

        if (containerObject != null)
        {
            popupContainer =
                containerObject.GetComponent<RectTransform>();
        }

        if (popupPrefab == null)
            Debug.LogError("SystemErrorPanel prefab not found in Resources!");

        if (popupContainer == null)
            Debug.LogError("PopupContainer not found in Canvas!");
    }

    void Update()
    {
        if (enableTestKey && Keyboard.current != null)
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                TriggerPopupAttack();
            }
        }
    }

    public void TriggerPopupAttack()
    {
        if (isSpawning || activePopupCount > 0 ||
            popupPrefab == null || popupContainer == null)
            return;

        StartCoroutine(SpawnPopups());
    }

    IEnumerator SpawnPopups()
    {
        isSpawning = true;

        for (int i = 0; i < popupCount; i++)
        {
            GameObject popup = Instantiate(
                popupPrefab,
                popupContainer
            );

            SystemErrorPopup popupScript =
                popup.GetComponent<SystemErrorPopup>();

            if (popupScript != null)
            {
                activePopupCount++;

                popupScript.OnPopupClosed = () =>
                {
                    activePopupCount--;
                };

                int randomIndex =
                    UnityEngine.Random.Range(0, errorTitles.Length);

                int randomMessage =
                    UnityEngine.Random.Range(0, errorMessages.Length);

                popupScript.SetMessage(
                    errorTitles[randomIndex],
                    errorCodes[randomIndex],
                    errorMessages[randomMessage]
                );
            }

            RectTransform popupRect =
                popup.GetComponent<RectTransform>();

            Vector2 halfSize = popupRect.rect.size / 2f;
            Rect bounds = popupContainer.rect;

            float minX = bounds.xMin + halfSize.x;
            float maxX = bounds.xMax - halfSize.x;
            float minY = bounds.yMin + halfSize.y;
            float maxY = bounds.yMax - halfSize.y;

            Vector2 newPosition;
            int attempts = 0;

            do
            {
                newPosition = new Vector2(
                    UnityEngine.Random.Range(minX, maxX),
                    UnityEngine.Random.Range(minY, maxY)
                );

                attempts++;

            } while (attempts < 100 && IsTooClose(newPosition));

            popupRect.anchoredPosition = newPosition;

            yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
    }

    bool IsTooClose(Vector2 position)
    {
        RectTransform[] existingPopups =
            popupContainer.GetComponentsInChildren<RectTransform>();

        foreach (RectTransform existing in existingPopups)
        {
            if (existing.gameObject == popupContainer.gameObject)
                continue;

            if (existing.GetComponent<SystemErrorPopup>() == null)
                continue;

            float distance = Vector2.Distance(
                position,
                existing.anchoredPosition
            );

            if (distance < minPopupDistance)
                return true;
        }

        return false;
    }
}
