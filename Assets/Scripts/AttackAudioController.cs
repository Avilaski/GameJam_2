using System.Collections;
using UnityEngine;

public class AttackAudioController : MonoBehaviour
{
    [SerializeField]
    private AudioSource startSource;
    [SerializeField]
    private AudioClip startClip;
    [SerializeField, Min(0f)]
    [Tooltip("Total start-sound time including its fade. Zero plays the full clip.")]
    private float startSoundDuration;
    [SerializeField, Min(0f)]
    private float startFadeOutDuration = 0.3f;
    [SerializeField]
    private AudioSource loopSource;
    [SerializeField, Min(0f)]
    private float fadeOutDuration = 1.5f;
    private float originalStartVolume;
    private float originalLoopVolume;

    private void Awake()
    {
        if (startSource != null)
        {
            originalStartVolume = startSource.volume;
        }

        if (loopSource != null)
        {
            originalLoopVolume = loopSource.volume;
        }
    }

    public void PlayAttack(float attackDuration)
    {
        StopAttack();
        if (attackDuration <= 0f)
        {
            return;
        }

        if (startSource != null && startClip != null)
        {
            startSource.PlayOneShot(startClip);
            if (startSoundDuration > 0f)
            {
                float duration = Mathf.Min(startSoundDuration, startClip.length, attackDuration);
                StartCoroutine(FadeSound(startSource, duration, startFadeOutDuration, originalStartVolume));
            }
        }

        if (loopSource != null && loopSource.clip != null)
        {
            loopSource.Play();
            StartCoroutine(FadeSound(loopSource, attackDuration, fadeOutDuration, originalLoopVolume));
        }
    }

    private IEnumerator FadeSound(AudioSource source, float duration, float fadeOut, float originalVolume)
    {
        float fadeDuration = Mathf.Min(fadeOut, duration);
        yield return new WaitForSeconds(duration - fadeDuration);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / fadeDuration;
            source.volume = Mathf.Lerp(originalVolume, 0f, progress);
            yield return null;
        }

        source.Stop();
        source.volume = originalVolume;
    }

    public void StopAttack()
    {
        StopAllCoroutines();
        if (startSource != null)
        {
            startSource.Stop();
            startSource.volume = originalStartVolume;
        }

        if (loopSource != null)
        {
            loopSource.Stop();
            loopSource.volume = originalLoopVolume;
        }
    }

    private void OnDisable()
    {
        StopAttack();
    }
}
