using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPattern1 : MonoBehaviour
{
    [SerializeField]
    private SmallRockAttackPreset defaultPreset;
    private SmallRockAttackPreset activePreset;
    [SerializeField]
    private GameObject rockPrefab;
    [SerializeField]
    private MeshCollider arenaBounds;
    private const int PlacementAttempts = 50;
    private readonly List<Vector3> spawnPositions = new List<Vector3>();
    private readonly List<GameObject> activeRocks = new List<GameObject>();
    public bool IsPlaying { get; private set; }

    [ContextMenu("Play Pattern")]
    public void PlayPattern()
    {
        PlayPattern(defaultPreset);
    }

    public void PlayPattern(SmallRockAttackPreset preset)
    {
        if (!Application.isPlaying || IsPlaying || preset == null)
        {
            return;
        }

        if (rockPrefab == null || rockPrefab.GetComponent<SmallRockAttackController>() == null || arenaBounds == null || arenaBounds.sharedMesh == null)
        {
            Debug.LogError("Assign the rock prefab and ArenaBounds mesh collider.", this);
            return;
        }

        Vector3 scale = arenaBounds.transform.lossyScale;
        Bounds bounds = arenaBounds.sharedMesh.bounds;
        if (Mathf.Abs(scale.x) < 0.001f || Mathf.Abs(scale.z) < 0.001f ||
            bounds.size.x * Mathf.Abs(scale.x) <= preset.EdgeMargin * 2f ||
            bounds.size.z * Mathf.Abs(scale.z) <= preset.EdgeMargin * 2f)
        {
            Debug.LogError("ArenaBounds must be wider and longer than twice the edge margin.", this);
            return;
        }

        spawnPositions.Clear();
        activeRocks.Clear();
        activePreset = Instantiate(preset);
        IsPlaying = true;
        StartCoroutine(SpawnRocks());
    }

    private IEnumerator SpawnRocks()
    {
        for (int i = 0; i < activePreset.RockCount; i++)
        {
            if (!TryGetPosition(out Vector3 position))
            {
                continue;
            }

            spawnPositions.Add(position);
            GameObject rock = Instantiate(rockPrefab, position, rockPrefab.transform.rotation);
            rock.GetComponent<SmallRockAttackController>().Configure(activePreset);
            activeRocks.Add(rock);
            if (i < activePreset.RockCount - 1 && activePreset.SpawnInterval > 0f)
            {
                yield return new WaitForSeconds(activePreset.SpawnInterval);
            }
        }

        while (activeRocks.Count > 0)
        {
            for (int i = activeRocks.Count - 1; i >= 0; i--)
            {
                if (activeRocks[i] == null)
                {
                    activeRocks.RemoveAt(i);
                }
            }

            yield return null;
        }

        IsPlaying = false;
        ClearPreset();
    }

    private bool TryGetPosition(out Vector3 position)
    {
        Bounds bounds = arenaBounds.sharedMesh.bounds;
        Vector3 scale = arenaBounds.transform.lossyScale;
        float marginX = activePreset.EdgeMargin / Mathf.Abs(scale.x);
        float marginZ = activePreset.EdgeMargin / Mathf.Abs(scale.z);
        for (int i = 0; i < PlacementAttempts; i++)
        {
            Vector3 localPosition = new Vector3(
                Random.Range(bounds.min.x + marginX, bounds.max.x - marginX),
                bounds.max.y,
                Random.Range(bounds.min.z + marginZ, bounds.max.z - marginZ));
            position = arenaBounds.transform.TransformPoint(localPosition) + Vector3.up * activePreset.HeightOffset;
            bool clear = true;

            foreach (Vector3 previous in spawnPositions)
            {
                Vector3 difference = position - previous;
                difference.y = 0f;
                if (difference.sqrMagnitude < activePreset.MinimumSpacing * activePreset.MinimumSpacing)
                {
                    clear = false;
                    break;
                }
            }

            if (clear)
            {
                return true;
            }
        }

        position = Vector3.zero;
        return false;
    }

    public void StopPattern()
    {
        StopAllCoroutines();
        foreach (GameObject rock in activeRocks)
        {
            if (rock != null)
            {
                rock.SetActive(false);
                Destroy(rock);
            }
        }

        activeRocks.Clear();
        spawnPositions.Clear();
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
