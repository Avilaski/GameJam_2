using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPattern2 : MonoBehaviour
{
    [SerializeField]
    private RockWallAttackPreset defaultPreset;
    private RockWallAttackPreset activePreset;
    [SerializeField]
    private RockWallPatternController[] patternPrefabs;
    [SerializeField]
    private Transform wallStart;
    [SerializeField]
    private Transform wallEnd;
    private readonly List<RockWallPatternController> activePatterns = new List<RockWallPatternController>();
    public bool IsPlaying { get; private set; }

    [ContextMenu("Play Pattern")]
    public void PlayPattern()
    {
        PlayPattern(defaultPreset);
    }

    public void PlayPattern(RockWallAttackPreset preset)
    {
        if (!Application.isPlaying || IsPlaying || preset == null)
        {
            return;
        }

        if (wallStart == null || wallEnd == null || patternPrefabs == null ||
            patternPrefabs.Length == 0 || preset.MovementSpeed <= 0f ||
            Vector3.Distance(wallStart.position, wallEnd.position) < 0.01f)
        {
            Debug.LogError("Assign wall patterns, distinct WallStart and WallEnd transforms, and positive movement speed.", this);
            return;
        }

        foreach (RockWallPatternController prefab in patternPrefabs)
        {
            if (prefab == null)
            {
                Debug.LogError("Assign a wall pattern prefab to every entry.", this);
                return;
            }
        }

        foreach (int index in preset.LayoutIndices)
        {
            if (index < 0 || index >= patternPrefabs.Length)
            {
                Debug.LogError("Preset layout indices must refer to assigned wall layouts.", this);
                return;
            }
        }

        activePreset = Instantiate(preset);
        IsPlaying = true;
        StartCoroutine(SpawnPatterns());
    }

    private IEnumerator SpawnPatterns()
    {
        for (int i = 0; i < activePreset.WaveCount; i++)
        {
            int count = activePreset.LayoutIndices.Length > 0 ? activePreset.LayoutIndices.Length : patternPrefabs.Length;
            int choice = activePreset.RandomOrder ? Random.Range(0, count) : i % count;
            int index = activePreset.LayoutIndices.Length > 0 ? activePreset.LayoutIndices[choice] : choice;
            SpawnPattern(patternPrefabs[index]);
            if (i < activePreset.WaveCount - 1 && activePreset.SpawnInterval > 0f)
            {
                yield return new WaitForSeconds(activePreset.SpawnInterval);
            }
        }

        while (activePatterns.Count > 0)
        {
            activePatterns.RemoveAll(pattern => pattern == null);
            yield return null;
        }

        IsPlaying = false;
        ClearPreset();
    }

    private void SpawnPattern(RockWallPatternController prefab)
    {
        Vector3 start = wallStart.position;
        Vector3 end = wallEnd.position;
        Vector3 direction = (end - start).normalized;
        float travelDistance = Vector3.Distance(start, end);
        RockWallPatternController instance = Instantiate(prefab, start, wallStart.rotation);
        instance.BeginPattern(direction, travelDistance, activePreset.MovementSpeed, activePreset);
        activePatterns.Add(instance);
    }

    public void StopPattern()
    {
        StopAllCoroutines();
        foreach (RockWallPatternController pattern in activePatterns)
        {
            if (pattern != null)
            {
                pattern.gameObject.SetActive(false);
                Destroy(pattern.gameObject);
            }
        }

        activePatterns.Clear();
        IsPlaying = false;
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

}
