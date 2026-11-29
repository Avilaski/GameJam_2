using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPattern1 : MonoBehaviour
{
    [SerializeField]
    private GameObject rockPrefab;
    [SerializeField]
    private MeshCollider arenaBounds;
    [SerializeField, Min(0f)]
    private float edgeMargin = 3f;
    [SerializeField, Min(0f)]
    private float minimumSpacing = 5f;
    [SerializeField, Min(1)]
    private int rockCount = 8;
    [SerializeField, Min(0f)]
    private float spawnInterval = 0.35f;
    [SerializeField]
    private float heightOffset;
    [SerializeField]
    private bool playOnStart;
    private const int PlacementAttempts = 50;
    private readonly List<Vector3> spawnPositions = new List<Vector3>();
    private readonly List<GameObject> activeRocks = new List<GameObject>();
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

        if (rockPrefab == null || arenaBounds == null || arenaBounds.sharedMesh == null)
        {
            Debug.LogError("Assign the rock prefab and ArenaBounds mesh collider.", this);
            return;
        }

        Vector3 scale = arenaBounds.transform.lossyScale;
        Bounds bounds = arenaBounds.sharedMesh.bounds;
        if (Mathf.Abs(scale.x) < 0.001f || Mathf.Abs(scale.z) < 0.001f ||
            bounds.size.x * Mathf.Abs(scale.x) <= edgeMargin * 2f ||
            bounds.size.z * Mathf.Abs(scale.z) <= edgeMargin * 2f)
        {
            Debug.LogError("ArenaBounds must be wider and longer than twice the edge margin.", this);
            return;
        }

        spawnPositions.Clear();
        activeRocks.Clear();
        IsPlaying = true;
        StartCoroutine(SpawnRocks());
    }

    private IEnumerator SpawnRocks()
    {
        for (int i = 0; i < rockCount; i++)
        {
            if (!TryGetPosition(out Vector3 position))
            {
                continue;
            }

            spawnPositions.Add(position);
            GameObject rock = Instantiate(rockPrefab, position, rockPrefab.transform.rotation);
            activeRocks.Add(rock);
            if (i < rockCount - 1)
            {
                yield return new WaitForSeconds(spawnInterval);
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
    }

    private bool TryGetPosition(out Vector3 position)
    {
        Bounds bounds = arenaBounds.sharedMesh.bounds;
        Vector3 scale = arenaBounds.transform.lossyScale;
        float marginX = edgeMargin / Mathf.Abs(scale.x);
        float marginZ = edgeMargin / Mathf.Abs(scale.z);
        for (int i = 0; i < PlacementAttempts; i++)
        {
            Vector3 localPosition = new Vector3(
                Random.Range(bounds.min.x + marginX, bounds.max.x - marginX),
                bounds.max.y,
                Random.Range(bounds.min.z + marginZ, bounds.max.z - marginZ));
            position = arenaBounds.transform.TransformPoint(localPosition) + Vector3.up * heightOffset;
            bool clear = true;

            foreach (Vector3 previous in spawnPositions)
            {
                Vector3 difference = position - previous;
                difference.y = 0f;
                if (difference.sqrMagnitude < minimumSpacing * minimumSpacing)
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

    private void OnDisable()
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
    }
}
