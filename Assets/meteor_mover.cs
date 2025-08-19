using UnityEngine;

public class MeteorMover : MonoBehaviour
{
    private Vector3 target;
    public float speed = 5f;
    public bool hastarget = false;
    private GameObject explosionprefab;
    public void SetTarget(Vector3 targetPos,GameObject explode)
    {
        target = targetPos;
        explosionprefab = explode;
        hastarget = true;
    }

    private void Update()
    {
        if (target != null && hastarget)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            transform.position = new Vector3(transform.position.x, transform.position.y, 0); // Keep z position constant

            
        }
        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            Instantiate(explosionprefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Meteor collided with: " + collision.gameObject.name);
        if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject); // Destroy meteor on landing
            if (explosionprefab != null)
            {
                Instantiate(explosionprefab, transform.position, Quaternion.identity);
            }
        }
        if (collision.CompareTag("Player"))
        {
            // Handle player collision (e.g., damage player, game over, etc.)
            // Assuming you have a PlayerHealth script to handle damage
            collision.GetComponent<PlayerHealth>().TakeDamage(30); // Example damage
            Debug.Log("Meteor hit the player!");
            if (explosionprefab != null)
            {
                Instantiate(explosionprefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject); // Optionally destroy meteor on player collision
        }
    }
}