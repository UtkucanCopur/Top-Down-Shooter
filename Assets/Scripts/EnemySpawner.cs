using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject enemy2Prefab;
    private float spawnInterval = 2f;
    private float spawnTimer = 0f;
    private float spawnRadius = 10f;
    private Transform playerTransform;
    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }
    private void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemy();
            SpawnEnemy2();
            spawnTimer = 0f;
        }
    }
    private void SpawnEnemy()
    {
        Vector2 spawnPosition = (Vector2)playerTransform.position + Random.insideUnitCircle * spawnRadius;
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.GetComponent<Enemy>().player = playerTransform.gameObject;
    }

    private void SpawnEnemy2()
    {
        Vector2 spawnPosition = (Vector2)playerTransform.position + Random.insideUnitCircle * spawnRadius;
        GameObject enemy2 = Instantiate(enemy2Prefab, spawnPosition, Quaternion.identity);
        enemy2.GetComponent<Enemy2>().player = playerTransform.gameObject;
    }





}
