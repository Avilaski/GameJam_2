
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverSequence : MonoBehaviour
{
    [Header("References")]
    public Camera mainCamera;
    public CanvasGroup darkOverlay;
    public CanvasGroup dialogueBox;
    public CanvasGroup choiceContainer;

    [Header("Boss Audio")]
    public AudioSource bossAudioSource;
    public AudioClip growlSound;

    [Header("Camera Settings")]
    public float zoomedFOV = 35f;
    public float zoomDuration = 1.5f;

    [Header("Sequence Settings")]
    public float darkenDuration = 1.2f;
    public float roarWaitDuration = 2f;
    public float choicesDelay = 2f;
    public float choicesFadeDuration = 1f;

    void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(PlayGameOverSequence());
    }

    IEnumerator PlayGameOverSequence()
    {
        // Hide and disable choices initially
        if (choiceContainer != null)
        {
            choiceContainer.alpha = 0f;
            choiceContainer.interactable = false;
            choiceContainer.blocksRaycasts = false;
        }

        // Hide dialogue initially
        if (dialogueBox != null)
            dialogueBox.alpha = 0f;

        // Play boss growl immediately
        if (bossAudioSource != null && growlSound != null)
        {
            yield return new WaitForSeconds(1f);
            bossAudioSource.PlayOneShot(growlSound);
        }

        // Darken screen and zoom camera simultaneously
        StartCoroutine(FadeIn(darkOverlay, 0.55f, darkenDuration));
        StartCoroutine(ZoomCamera());

        // Wait for the growl to finish
        yield return new WaitForSeconds(roarWaitDuration);

        // Show dialogue box
        if (dialogueBox != null)
            dialogueBox.alpha = 1f;

        // Wait before showing choices
        yield return new WaitForSeconds(choicesDelay);

        // Fade in choices
        yield return StartCoroutine(
            FadeIn(choiceContainer, 1f, choicesFadeDuration)
        );

        // Enable button interaction
        if (choiceContainer != null)
        {
            choiceContainer.interactable = true;
            choiceContainer.blocksRaycasts = true;
        }

        Debug.Log("Game Over sequence finished.");
    }

    IEnumerator FadeIn(CanvasGroup group, float targetAlpha, float duration)
    {
        if (group == null)
            yield break;

        float startAlpha = group.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            group.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / duration
            );

            yield return null;
        }

        group.alpha = targetAlpha;
    }

    IEnumerator ZoomCamera()
    {
        if (mainCamera == null)
            yield break;

        float startingFOV = mainCamera.fieldOfView;
        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.deltaTime;

            mainCamera.fieldOfView = Mathf.Lerp(
                startingFOV,
                zoomedFOV,
                elapsed / zoomDuration
            );

            yield return null;
        }

        mainCamera.fieldOfView = zoomedFOV;
    }

    public void ChallengeAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MutantFight");
    }

    public void ExitGame()
    {
        Debug.Log("Exiting game...");

        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
