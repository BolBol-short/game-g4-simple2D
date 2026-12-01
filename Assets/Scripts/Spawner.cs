using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private Renderer floor;
    [SerializeField] private Renderer ceiling;
    [SerializeField] private float spawnX = 11f;
    [SerializeField] private float startGapSeconds = 1.6f;
    [SerializeField] private float minGapSeconds = 0.9f;

    private float elapsed;
    private float nextGap = 1f;

    void Update()
    {
        elapsed += Time.deltaTime;

        if (elapsed >= nextGap)
        {
            elapsed = 0f;
            SpawnObstacle();

            // Faster game = shorter gap (6 is the start speed).
            // Never below minGapSeconds so the player always has time to flip.
            nextGap = startGapSeconds * 6f / GameManager.CurrentSpeed;
            nextGap = Mathf.Max(minGapSeconds, nextGap) + Random.Range(0f, 0.5f);
        }
    }

    void SpawnObstacle()
    {
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];

        // Centered on the floor/ceiling edge, so only half of it shows
        float y;
        if (Random.value < 0.5f)
            y = ceiling.bounds.min.y;
        else
            y = floor.bounds.max.y;

        Instantiate(prefab, new Vector3(spawnX, y, 0f), Quaternion.identity);
    }
}
