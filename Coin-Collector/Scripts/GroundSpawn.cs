
using UnityEngine;

public class GroundSpawn : MonoBehaviour
{
    public GameObject groundPrefab;

    public float groundWidth = 10f;

    private float nextSpawnX = 0f;

    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            SpawnGround();
        }
    }

    void SpawnGround()
    {
        Vector3 spawnPosition = new Vector3(
            nextSpawnX,
            0,
            0
        );

        Instantiate(groundPrefab, spawnPosition, Quaternion.identity);

        nextSpawnX += groundWidth;
    }
}
