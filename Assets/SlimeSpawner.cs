using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeSpawner : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject snailPrefab; // Reference to the slime prefab
    public Transform spawnPoint; // Point where slimes will be spawned
    public float spawnInterval = 4f; // Time interval between spawns
    private float minspeedincrement = 0.4f; // Speed increment for each slime
    private float speedincrease = 0.4f; // Speed increase value
    void Start()
    {
        InvokeRepeating("SnailSpawnerUpdate", 0f, spawnInterval); // Start the spawning coroutine
    }

    // Update is called once per frame
    void SnailSpawnerUpdate()
    {
        
        // Start the spawning coroutine
        GameObject slime = Instantiate(snailPrefab, spawnPoint.position, Quaternion.identity);
        slime.GetComponent<snail_movement>().speed += speedincrease; // Increment the speed of the slime
        speedincrease += minspeedincrement; // Update the speed increase value for the next slime
    }
}
