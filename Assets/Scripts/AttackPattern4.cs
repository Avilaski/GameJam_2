using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPattern4 : MonoBehaviour
{
    [SerializeField]
    private PopupAttackPreset defaultPreset;
    private PopupAttackPreset activePreset;
    [SerializeField]
    private GameObject popupPrefab;
    [SerializeField]
    private RectTransform popupContainer;

    private bool isSpawning = false;
    private int activePopupCount = 0;
    private readonly List<GameObject> activePopups = new List<GameObject>();
    public bool IsPlaying => isSpawning || activePopupCount > 0;
    public bool IsReady => popupPrefab != null && popupContainer != null;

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

    private void Awake()
    {
        if (popupPrefab == null)
        {
            popupPrefab = Resources.Load<GameObject>("Error Prefab/SystemErrorPanel");
        }

        GameObject containerObject =
            GameObject.Find("PopupContainer");

        if (popupContainer == null && containerObject != null)
        {
            popupContainer =
                containerObject.GetComponent<RectTransform>();
        }

        if (popupPrefab == null || popupContainer == null)
        {
            Debug.LogError("Assign the popup prefab and container.", this);
        }
    }

    [ContextMenu("Play Pattern")]
    public void PlayPattern()
    {
        PlayPattern(defaultPreset);
    }

    public void PlayPattern(PopupAttackPreset preset)
    {
        if (!Application.isPlaying || preset == null || isSpawning || activePopupCount > 0 ||
            popupPrefab == null || popupContainer == null)
        {
            return;
        }

        if (popupPrefab.GetComponent<SystemErrorPopupController>() == null || popupPrefab.GetComponent<RectTransform>() == null)
        {
            Debug.LogError("The popup prefab needs its popup controller and a RectTransform.", this);
            return;
        }

        activePreset = Instantiate(preset);
        StartCoroutine(SpawnPopups());
    }

    private IEnumerator SpawnPopups()
    {
        isSpawning = true;
        activePopups.RemoveAll(popup => popup == null);

        for (int i = 0; i < activePreset.PopupCount; i++)
        {
            GameObject popup = Instantiate(
                popupPrefab,
                popupContainer
            );

            activePopups.Add(popup);

            SystemErrorPopupController popupScript =
                popup.GetComponent<SystemErrorPopupController>();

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

            Vector2 halfSize = Vector2.Scale(popupRect.rect.size, new Vector2(
                Mathf.Abs(popupRect.localScale.x), Mathf.Abs(popupRect.localScale.y))) / 2f;
            Rect bounds = popupContainer.rect;

            float minX = bounds.xMin + halfSize.x;
            float maxX = bounds.xMax - halfSize.x;
            float minY = bounds.yMin + halfSize.y;
            float maxY = bounds.yMax - halfSize.y;
            if (minX > maxX)
            {
                minX = maxX = bounds.center.x;
            }

            if (minY > maxY)
            {
                minY = maxY = bounds.center.y;
            }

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

            if (i < activePreset.PopupCount - 1 && activePreset.SpawnInterval > 0f)
            {
                yield return new WaitForSeconds(activePreset.SpawnInterval);
            }
        }

        isSpawning = false;
        ClearPreset();
    }

    public void StopPattern()
    {
        StopAllCoroutines();
        isSpawning = false;
        activePopupCount = 0;
        foreach (GameObject popup in activePopups)
        {
            if (popup != null)
            {
                SystemErrorPopupController popupScript = popup.GetComponent<SystemErrorPopupController>();
                if (popupScript != null)
                {
                    popupScript.OnPopupClosed = null;
                }

                popup.SetActive(false);
                Destroy(popup);
            }
        }

        activePopups.Clear();
        ClearPreset();
    }

    private void ClearPreset()
    {
        if (activePreset != null)
        {
            Destroy(activePreset);
            activePreset = null;
        }
    }

    private void OnDisable()
    {
        StopPattern();
    }

    private bool IsTooClose(Vector2 position)
    {
        RectTransform[] existingPopups =
            popupContainer.GetComponentsInChildren<RectTransform>();

        foreach (RectTransform existing in existingPopups)
        {
            if (existing.gameObject == popupContainer.gameObject)
            {
                continue;
            }

            if (existing.GetComponent<SystemErrorPopupController>() == null)
            {
                continue;
            }

            float distance = Vector2.Distance(
                position,
                existing.anchoredPosition
            );

            if (distance < activePreset.MinPopupDistance)
            {
                return true;
            }
        }

        return false;
    }
}
