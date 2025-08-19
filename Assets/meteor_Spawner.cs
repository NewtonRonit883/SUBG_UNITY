using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    [Header("Meteor Settings")]
    public GameObject meteorPrefab;
    public Transform spawnPoint; // Point where meteors spawn
    public Transform destroypoint;
    public float spawnInterval = 15f;
    public GameObject explosionPrefab;

    [Header("Landing Area")]
    public float minX = -5f;
    public float maxX = 5f;
    

    private void Start()
    {
        //groundY = GameObject.FindGameObjectWithTag("Ground").transform.position.y; // Get ground Y position
        InvokeRepeating(nameof(SpawnMeteor), 1f, spawnInterval);
    }

    void SpawnMeteor()
    {
        if (meteorPrefab == null || spawnPoint == null) return;

        // Spawn meteor at spawn point
        GameObject meteor = Instantiate(meteorPrefab, spawnPoint.position, Quaternion.identity);

        // Choose random landing x
        float targetX = Random.Range(minX, maxX);
        Vector3 targetPos = new Vector3(targetX, destroypoint.position.y, 0);

        // Add MeteorMover script for movement
        meteor.AddComponent<MeteorMover>().SetTarget(targetPos,explosionPrefab);
    }
}
