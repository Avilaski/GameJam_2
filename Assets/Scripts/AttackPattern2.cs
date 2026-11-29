using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPattern2 : MonoBehaviour
{
    [SerializeField]
    private RockWallPatternController[] patternPrefabs;
    [SerializeField]
    private Transform wallStart;
    [SerializeField]
    private Transform wallEnd;
    [SerializeField, Min(0.01f)]
    private float movementSpeed = 5f;
    [SerializeField, Min(1)]
    private int waveCount = 5;
    [SerializeField, Min(0f)]
    private float spawnInterval = 3f;
    [SerializeField]
    private bool randomOrder = true;
    [SerializeField]
    private bool playOnStart;
    private readonly List<RockWallPatternController> activePatterns = new List<RockWallPatternController>();
    public bool IsPlaying { get; private set; }

    private void Start()
    {
        if (playOnStart)
        {
            PlayPattern();
        }
    }

    [ContextMenu("Play Pattern")]
    public void PlayPattern()
    {
        if (!Application.isPlaying || IsPlaying)
        {
            return;
        }

        if (wallStart == null || wallEnd == null || patternPrefabs == null ||
            patternPrefabs.Length == 0 || movementSpeed <= 0f ||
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

        IsPlaying = true;
        StartCoroutine(SpawnPatterns());
    }

    private IEnumerator SpawnPatterns()
    {
        for (int i = 0; i < waveCount; i++)
        {
            int index = randomOrder ? Random.Range(0, patternPrefabs.Length) : i % patternPrefabs.Length;
            SpawnPattern(patternPrefabs[index]);
            if (i < waveCount - 1)
            {
                yield return new WaitForSeconds(spawnInterval);
            }
        }

        while (activePatterns.Count > 0)
        {
            activePatterns.RemoveAll(pattern => pattern == null);
            yield return null;
        }

        IsPlaying = false;
    }

    private void SpawnPattern(RockWallPatternController prefab)
    {
        Vector3 start = wallStart.position;
        Vector3 end = wallEnd.position;
        Vector3 direction = (end - start).normalized;
        float travelDistance = Vector3.Distance(start, end);
        RockWallPatternController instance = Instantiate(prefab, start, wallStart.rotation);
        instance.BeginPattern(direction, travelDistance, movementSpeed);
        activePatterns.Add(instance);
    }

    private void OnDisable()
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
    }
}
