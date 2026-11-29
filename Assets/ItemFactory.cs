using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    [Header("Prefab 設定")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("難度設定")]
    public float interval = 1.2f;
    public float speed = 6f;
    [Range(0f, 1f)] public float bombRate = 0.25f;

    [Header("九宮格上方生成座標")]
    public float spawnY = 10f;
    public float[] gridCoords = new float[] { -2f, 0f, 2f };

    [Header("導演參考（可留空自動尋找）")]
    public GameDirector director;

    private float timer;

    private void Awake()
    {
        if (director == null)
        {
            director = FindFirstObjectByType<GameDirector>();
        }
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void Update()
    {
        if (director != null && director.IsGameOver) return;
        if (applePrefab == null || bombPrefab == null || gridCoords == null || gridCoords.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    public void ApplyLevelConfig(float newInterval, float newSpeed, float newBombRate)
    {
        interval = newInterval;
        speed = newSpeed;
        bombRate = newBombRate;
        timer = 0f;
    }

    private void SpawnItem()
    {
        float x = gridCoords[Random.Range(0, gridCoords.Length)];
        float z = gridCoords[Random.Range(0, gridCoords.Length)];
        Vector3 spawnPos = new Vector3(x, spawnY, z);

        bool spawnBomb = Random.value < bombRate;
        GameObject prefab = spawnBomb ? bombPrefab : applePrefab;
        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        FallingItem falling = obj.GetComponent<FallingItem>();
        if (falling != null)
        {
            falling.Initialize(speed, spawnBomb ? -10 : 10, director);
        }
    }
}