
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SystemErrorPopupController : MonoBehaviour
{
    [Header("Popup Button")]
    public Button closeButton;

    [Header("Popup Text")]
    public TMP_Text errorTitle;
    public TMP_Text errorMessage;

    [Header("Click Sound")]
    public AudioSource audioSource;
    public AudioClip closeSFX;

    public Action OnPopupClosed;
    private bool isClosed;

    private void Start()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(ClosePopup);
        }
    }

    public void SetMessage(string title, string code, string message)
    {
        errorTitle.text = title;
        errorMessage.text = message;
    }

    public void ClosePopup()
    {
        if (isClosed)
        {
            return;
        }

        isClosed = true;
        if (audioSource != null && closeSFX != null)
        {
            AudioSource.PlayClipAtPoint(closeSFX, Camera.main != null ? Camera.main.transform.position : Vector3.zero);
        }

        NotifyClosed();
        Destroy(gameObject);
    }

    private void NotifyClosed()
    {
        Action callback = OnPopupClosed;
        OnPopupClosed = null;
        callback?.Invoke();
    }

    private void OnDestroy()
    {
        NotifyClosed();
    }

}
