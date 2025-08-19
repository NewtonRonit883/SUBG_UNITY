using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;

public class playermovement : MonoBehaviour
{
    // Start is called before the first frame update
    public float moveSpeed = 5f;  
    public float jump = 5f;
    private Rigidbody2D rigidb;
    private Animator animator;
    float dir;
    private bool grounded = true;
   

    private SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        dir = Input.GetAxis("Horizontal");
        FlipX(dir);
        animator.SetFloat("Speed", Mathf.Abs(dir));
        transform.rotation = Quaternion.Euler(0, 180, 0); // Reset rotation to avoid unwanted rotations 
        if (Input.GetButton("Jump") && grounded)
        {
            Jump();
        }
    }
    public void Jump()
    {
        if (grounded)
        {
            rigidb.velocity = new Vector2(rigidb.velocity.x, jump);

            grounded = false;
            
            animator.SetBool("Jump", true);
            
        }

    }
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(dir, 0, 0);
        transform.position += moveSpeed*movement * Time.deltaTime;
    }
    private void FlipX(float dir)
    {
        if (dir > 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (dir < 0)
        {
            spriteRenderer.flipX = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        

        if (collision.collider.tag == "Ground")
        {
            
            grounded = true;
            
            animator.SetBool("Jump", false);
        }
        

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.tag == "Enemy")
        {
            GetComponent<PlayerHealth>().TakeDamage(10); // Assuming you have a PlayerHealth script to handle damage
        }
    }
}
