using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private Collider arena;
    [SerializeField] private float interval = 2f;

    private void Start()
    {
        InvokeRepeating(nameof(Spawn), interval, interval);
    }

    private void Spawn()
    {
        Bounds area = arena.bounds;
        Vector3 position = new Vector3(
            Random.Range(area.min.x + 0.5f, area.max.x - 0.5f),
            area.max.y + 0.5f,
            Random.Range(area.min.z + 0.5f, area.max.z - 0.5f));

        Instantiate(coinPrefab, position, Quaternion.identity);
    }
}
