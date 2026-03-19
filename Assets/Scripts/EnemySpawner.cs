using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public bool autoSpawn = true;
    public float autoSpawnInterval = 1.5f;

    private float _timer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnEnemy();
        }

        if (!autoSpawn || enemyPrefab == null)
        {
            return;
        }

        _timer += Time.deltaTime;
        if (_timer >= autoSpawnInterval)
        {
            _timer = 0f;
            SpawnEnemy();
        }
    }

    public void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            return;
        }

        Instantiate(enemyPrefab, transform.position, Quaternion.identity);
    }
}
