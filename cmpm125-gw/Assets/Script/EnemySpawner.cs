using UnityEngine;
// source from: https://www.youtube.com/watch?v=pQajI2xHe5U
public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int startCount = 5;
    public float spawnInterval = 2f;
    public Vector2 minXZ = new Vector2(-30, -30);
    public Vector2 maxXZ = new Vector2(30, 30);
	public float healthScaleIntervalSeconds = 10f;
	public int healthIncrease = 3;

    void Start()
    {
        for (int i = 0; i < startCount; i++)
            SpawnOne();

        InvokeRepeating(nameof(SpawnOne), spawnInterval, spawnInterval);
		Debug.Log($"[EnemySpawner] Scheduling health scaling every {healthScaleIntervalSeconds}s, +{healthIncrease} each time");
		InvokeRepeating(nameof(ScaleEnemiesHealth), healthScaleIntervalSeconds, healthScaleIntervalSeconds);
    }

    void SpawnOne()
    {
        float x = Random.Range(minXZ.x, maxXZ.x);
        float z = Random.Range(minXZ.y, maxXZ.y);
        Vector3 pos = new Vector3(x, 0f, z);

        Instantiate(enemyPrefab, pos, Quaternion.identity);
    }

	void ScaleEnemiesHealth()
	{
		Enemy[] enemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
		Debug.Log($"[EnemySpawner] Scaling health for {enemies.Length} enemies by +{healthIncrease}");
		foreach (var enemy in enemies)
		{
			enemy.MaxHealth += healthIncrease;
			enemy.CurrentHealth += healthIncrease;
			if (enemy.healthBar != null)
			{
				enemy.healthBar.SetMaxHealth(enemy.MaxHealth);
				enemy.healthBar.SetHealth(enemy.CurrentHealth);
			}
		}
	}
}
