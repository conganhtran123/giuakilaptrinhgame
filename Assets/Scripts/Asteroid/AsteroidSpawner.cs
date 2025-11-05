using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public Camera mainCamera;
    public float offset = 0.1f; // 10% ngoài rìa màn hình

    public void Spawn(GameObject prefab)
    {
        Vector3 spawnPos = GetSpawnPosition();
        GameObject asteroid = Instantiate(prefab, spawnPos, Quaternion.identity);
    }

    private Vector3 GetSpawnPosition()
    {
        float rand = Random.value;
        Vector3 pos = Vector3.zero;

        // spawn ở ngoài rìa camera ±10%
        if (rand < 0.25f) // trái
        {
            pos = mainCamera.ViewportToWorldPoint(new Vector3(-offset, Random.value, mainCamera.nearClipPlane + 10));
        }
        else if (rand < 0.5f) // phải
        {
            pos = mainCamera.ViewportToWorldPoint(new Vector3(1 + offset, Random.value, mainCamera.nearClipPlane + 10));
        }
        else // trên
        {
            pos = mainCamera.ViewportToWorldPoint(new Vector3(Random.value, 1 + offset, mainCamera.nearClipPlane + 10));
        }

        pos.z = 0; // 2D game thì fix z = 0
        return pos;
    }
}
