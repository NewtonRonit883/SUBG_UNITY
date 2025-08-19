using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    // Start is called before the first frame update
    public int health = 100; // Default health value
    public RectTransform healthBar;
    public RectTransform oxygenBar;
    private float oxygenBarWidth;
    private float healthBarWidth;

    public GameObject deathprefab;

    void Start()
    {
        healthBarWidth = healthBar.sizeDelta.x;
        oxygenBarWidth = oxygenBar.sizeDelta.x;

    }
    private void Update()
    {
        // Update the oxygen bar size based on the player's health
        oxygenBarWidth-=Time.deltaTime;
        if (oxygenBarWidth < 0)
        {
            oxygenBarWidth = 0; // Prevent the oxygen bar from going below zero
        }
        oxygenBar.sizeDelta = new Vector2(oxygenBarWidth, oxygenBar.sizeDelta.y);

    }


    // Update is called once per frame
    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health < 0) health = 0; // Prevent health from going below zero
        float currenthealth = Mathf.Clamp(health, 0f, 100f); 
        healthBar.sizeDelta = new Vector2((currenthealth / 100f) * healthBarWidth, healthBar.sizeDelta.y);

        if (health <= 0)
        {
            
            Invoke("Die", 1.5f); // Delay before calling Die to allow for any final animations or effects
            gameObject.SetActive(false); // Disable the player object
            Instantiate(deathprefab, transform.position, Quaternion.identity); // Instantiate death effect prefab
        }
    }
    void Die()
    {
        SceneManager.LoadScene("ENDMENU"); // Load the end menu scene when health reaches zero
    }
}
