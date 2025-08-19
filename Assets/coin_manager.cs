using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class coin_manager : MonoBehaviour
{
    // Start is called before the first frame update
    public float minx = -10f;
    public float maxx = 10f;
    public float miny = -2f;
    public float maxy = 5f;
    public int coinCount = 0;
    public TextMeshProUGUI coinText;
    void Start()
    {
        coinText.text = ":0";
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Assuming the player has a script with a method to collect coins
            gameObject.SetActive(false); // Disable the coin object
            Invoke("Respawn", 2f); // Respawn the coin after 2 seconds

            coinCount++;
            coinText.text = ":" + coinCount.ToString();
        }
    }
    // Update is called once per frame
    void Respawn()
    {
        gameObject.SetActive(true); // Reactivate the coin object
        float randomX = Random.Range(minx, maxx);
        float randomY = Random.Range(miny, maxy);
        transform.position = new Vector3(randomX, randomY, 0f);
    }
}
