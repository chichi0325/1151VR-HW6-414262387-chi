using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [Header("預設參數")]
    public float fallSpeed = 6f;
    public int scoreDelta = 10;
    public float destroyY = -5f;

    private GameDirector director;

    public void Initialize(float speed, int delta, GameDirector gameDirector)
    {
        fallSpeed = speed;
        scoreDelta = delta;
        director = gameDirector;
    }

    private void Awake()
    {
        if (director == null)
        {
            director = FindAnyObjectByType<GameDirector>();
        }
    }

    private void Update()
    {
        if (director != null && director.IsGameOver) return;

        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (director != null && director.IsGameOver) return;

        if (other.CompareTag("Player") || other.CompareTag("Basket") || other.GetComponent<BasketController>() != null)
        {
            if (director != null)
            {
                director.AddScore(scoreDelta);
            }
            Destroy(gameObject);
        }
    }
}