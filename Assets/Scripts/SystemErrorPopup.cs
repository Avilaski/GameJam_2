
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SystemErrorPopup : MonoBehaviour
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
        if (audioSource != null && closeSFX != null)
        {
            AudioSource.PlayClipAtPoint(closeSFX, Camera.main.transform.position);
        }

        OnPopupClosed?.Invoke();
        Destroy(gameObject);
    }
}
