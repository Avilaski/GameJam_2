using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BossAttackController : MonoBehaviour
{
    [Header("Attack References")]
    [SerializeField]
    private AttackPattern3 laserPattern;
    [SerializeField]
    private AttackPattern4 popupPattern;
    [SerializeField]
    private AttackPattern1 smallRockPattern;
    [SerializeField]
    private AttackPattern2 wallPattern;
    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private BossAttackPreset[] attackPresets;

    [Header("Animation")]
    [SerializeField]
    private Animator attackAnimator;

    [Header("Attack Audio")]
    [SerializeField]
    private AudioClip flexingSound;
    [SerializeField]
    private AudioClip monsterAttackSound;
    [SerializeField]
    private AudioClip kaijuGrowlSound;
    [SerializeField]
    private AudioClip[] roarSounds;
    [SerializeField, Min(0f)]
    private float roarSoundDelay = 0.25f;
    [SerializeField, Range(0f, 1f)]
    private float attackSoundVolume = 0.6f;
    [SerializeField, Min(0f)]
    private float flexingSoundDelay = 0.25f;
    private AudioSource attackSoundSource;

    [Header("Fight Timing")]
    [SerializeField, Min(0.01f)]
    private float fightDuration = 150f;
    [SerializeField]
    private UnityEvent onFightCompleted = new UnityEvent();

    [Header("Attack Timing")]
    [Min(0f)]
    public float initialDelay = 5f;
    [Min(0f)]
    public float minimumActionInterval = 3f;
    [Min(0f)]
    public float maximumActionInterval = 6f;

    [Header("Attack Settings")]
    public bool automaticAttacks = true;
    public bool allowMultipleAttacks;
    private readonly List<BossAttackPreset> availablePresets = new List<BossAttackPreset>();
    private readonly Dictionary<BossAttackPreset, float> readyTimes = new Dictionary<BossAttackPreset, float>();
    private BossAttackPreset pendingPreset;
    private float nextActionTime;
    private bool isWindingUp;
    private float elapsed;
    public bool IsFightActive { get; private set; }
    public bool HasCompleted { get; private set; }
    public float RemainingTime => Mathf.Max(0f, fightDuration - elapsed);
    public UnityEvent OnFightCompleted => onFightCompleted;

    private void Awake()
    {
        attackSoundSource = gameObject.AddComponent<AudioSource>();
        attackSoundSource.playOnAwake = false;
        attackSoundSource.loop = false;
        attackSoundSource.spatialBlend = 0f;
        attackSoundSource.dopplerLevel = 0f;
    }

    private void Start()
    {
        if (playerHealth == null)
        {
            Debug.LogError("Assign the player health to the boss scheduler.", this);
            return;
        }

        IsFightActive = true;
        nextActionTime = Mathf.Max(0f, initialDelay);
    }

    private void Update()
    {
        if (!IsFightActive)
        {
            return;
        }

        if (playerHealth.currentHealth <= 0)
        {
            StopFight();
            return;
        }

        elapsed += Time.deltaTime;
        if (elapsed >= fightDuration)
        {
            HasCompleted = true;
            StopFight();
            onFightCompleted.Invoke();
            return;
        }

        if (automaticAttacks && elapsed >= nextActionTime && !isWindingUp)
        {
            SelectRandomAttack();
        }
    }

    public void SelectRandomAttack()
    {
        if (!IsFightActive || playerHealth.currentHealth <= 0 || isWindingUp || elapsed < nextActionTime ||
            (!allowMultipleAttacks && IsAnyAttackPlaying()) || attackPresets == null)
        {
            return;
        }

        availablePresets.Clear();
        float totalWeight = 0f;
        foreach (BossAttackPreset preset in attackPresets)
        {
            if (preset == null || preset.SelectionWeight <= 0f || availablePresets.Contains(preset) ||
                (readyTimes.TryGetValue(preset, out float readyTime) && elapsed < readyTime) || !CanPlay(preset))
            {
                continue;
            }

            availablePresets.Add(preset);
            totalWeight += preset.SelectionWeight;
        }

        if (availablePresets.Count == 0)
        {
            return;
        }

        float selection = Random.value * totalWeight;
        BossAttackPreset selected = availablePresets[availablePresets.Count - 1];
        foreach (BossAttackPreset preset in availablePresets)
        {
            selection -= preset.SelectionWeight;
            if (selection < 0f)
            {
                selected = preset;
                break;
            }
        }

        StartCoroutine(LaunchPreset(selected));
    }

    private bool CanPlay(BossAttackPreset preset)
    {
        if (preset is SmallRockAttackPreset)
        {
            return smallRockPattern != null && smallRockPattern.isActiveAndEnabled && !smallRockPattern.IsPlaying;
        }

        if (preset is RockWallAttackPreset)
        {
            return wallPattern != null && wallPattern.isActiveAndEnabled && !wallPattern.IsPlaying;
        }

        if (preset is LaserAttackPreset)
        {
            return laserPattern != null && laserPattern.isActiveAndEnabled && laserPattern.IsReady && !laserPattern.IsPlaying;
        }

        if (preset is PopupAttackPreset)
        {
            return popupPattern != null && popupPattern.isActiveAndEnabled && popupPattern.IsReady && !popupPattern.IsPlaying;
        }

        return false;
    }

    private IEnumerator LaunchPreset(BossAttackPreset preset)
    {
        isWindingUp = true;
        pendingPreset = Instantiate(preset);
        string animation = PlayAttackAnimation(pendingPreset);
        PlayAnimationSound(animation);
        if (pendingPreset.WindupDuration > 0f)
        {
            yield return new WaitForSeconds(pendingPreset.WindupDuration);
        }

        if (IsFightActive && playerHealth.currentHealth > 0 && CanPlay(pendingPreset))
        {
            if (pendingPreset is SmallRockAttackPreset rocks)
            {
                smallRockPattern.PlayPattern(rocks);
            }
            else if (pendingPreset is RockWallAttackPreset walls)
            {
                wallPattern.PlayPattern(walls);
            }
            else if (pendingPreset is LaserAttackPreset laser)
            {
                laserPattern.PlayPattern(laser);
            }
            else if (pendingPreset is PopupAttackPreset popups)
            {
                popupPattern.PlayPattern(popups);
            }

            readyTimes[preset] = elapsed + pendingPreset.Cooldown;
        }

        float minimum = Mathf.Max(0f, minimumActionInterval);
        nextActionTime = elapsed + Random.Range(minimum, Mathf.Max(minimum, maximumActionInterval));
        Destroy(pendingPreset);
        pendingPreset = null;
        isWindingUp = false;
    }

    private void PlayAnimationSound(string animation)
    {
        AudioClip clip = null;
        float delay = 0f;
        switch (animation)
        {
            case "Flexing":
                clip = ChooseSound(flexingSound, kaijuGrowlSound);
                delay = flexingSoundDelay;
                break;
            case "Punch":
            case "Swiping":
            case "Downward":
                clip = ChooseSound(monsterAttackSound, kaijuGrowlSound);
                break;
            case "Roar":
                if (roarSounds != null && roarSounds.Length > 0)
                {
                    clip = roarSounds[Random.Range(0, roarSounds.Length)];
                }

                delay = roarSoundDelay;
                break;
        }

        if (clip != null)
        {
            StartCoroutine(PlayDelayedAttackSound(clip, delay));
        }
    }

    private AudioClip ChooseSound(AudioClip first, AudioClip second)
    {
        if (first == null)
        {
            return second;
        }

        if (second == null)
        {
            return first;
        }

        return Random.value < 0.5f ? first : second;
    }

    private IEnumerator PlayDelayedAttackSound(AudioClip clip, float delay)
    {
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        if (IsFightActive && playerHealth != null && playerHealth.currentHealth > 0)
        {
            attackSoundSource.Stop();
            attackSoundSource.PlayOneShot(clip, attackSoundVolume);
        }
    }

    private string PlayAttackAnimation(BossAttackPreset preset)
    {
        string animation = null;
        if (preset is LaserAttackPreset)
        {
            animation = "Roar";
        }
        else if (preset is SmallRockAttackPreset || preset is RockWallAttackPreset)
        {
            string[] attacks = { "Flexing", "Punch", "Swiping", "Downward" };
            animation = attacks[Random.Range(0, attacks.Length)];
        }

        if (attackAnimator != null && animation != null)
        {
            attackAnimator.CrossFadeInFixedTime(animation, 0.1f, 0, 0f);
        }

        return animation;
    }

    private bool IsAnyAttackPlaying()
    {
        return (laserPattern != null && laserPattern.IsPlaying) ||
            (popupPattern != null && popupPattern.IsPlaying) ||
            (smallRockPattern != null && smallRockPattern.IsPlaying) ||
            (wallPattern != null && wallPattern.IsPlaying);
    }

    public void StopFight()
    {
        IsFightActive = false;
        if (attackSoundSource != null)
        {
            attackSoundSource.Stop();
        }
        StopAllCoroutines();
        isWindingUp = false;
        if (pendingPreset != null)
        {
            Destroy(pendingPreset);
            pendingPreset = null;
        }

        if (laserPattern != null)
        {
            laserPattern.StopPattern();
        }

        if (popupPattern != null)
        {
            popupPattern.StopPattern();
        }

        if (smallRockPattern != null)
        {
            smallRockPattern.StopPattern();
        }

        if (wallPattern != null)
        {
            wallPattern.StopPattern();
        }
    }

    private void OnDisable()
    {
        StopFight();
    }
}
