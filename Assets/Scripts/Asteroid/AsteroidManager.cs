using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    public AsteroidSpawner spawner;   // tham chiếu tới spawner
    public GameObject[] asteroidPrefabs; // chứa 3 prefab asteroid
    public float spawnInterval = 2f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Chọn ngẫu nhiên asteroid prefab
            int randomIndex = Random.Range(0, asteroidPrefabs.Length);
            GameObject prefab = asteroidPrefabs[randomIndex];

            // gọi spawner spawn
            spawner.Spawn(prefab);
        }
    }
}
