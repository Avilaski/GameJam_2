using UnityEngine;

public class FightMusicController : MonoBehaviour
{
    [SerializeField]
    private AudioClip music;
    [SerializeField, Range(0f, 1f)]
    private float volume = 0.35f;
    [SerializeField]
    private PlayerHealth playerHealth;
    [SerializeField]
    private BossAttackController bossController;
    private AudioSource musicSource;

    private void Awake()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.clip = music;
        musicSource.volume = volume;
    }

    private void Start()
    {
        if (music != null)
        {
            musicSource.Play();
        }

        if (bossController != null)
        {
            bossController.OnFightCompleted.AddListener(StopMusic);
        }
    }

    private void Update()
    {
        if (playerHealth != null && playerHealth.currentHealth <= 0)
        {
            StopMusic();
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    private void OnDisable()
    {
        StopMusic();
    }

    private void OnDestroy()
    {
        if (bossController != null)
        {
            bossController.OnFightCompleted.RemoveListener(StopMusic);
        }
    }
}
