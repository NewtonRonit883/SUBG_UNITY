using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class snail_movement : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed = 2.0f;
    [SerializeField] private Transform Left;
    [SerializeField] private Transform Right;
    public float dir = -1.0f;
    void Start()
    {
        Left = GameObject.FindGameObjectWithTag("left").transform;
        Right = GameObject.FindGameObjectWithTag("right").transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = new Vector3(dir,0,0);
        transform.position += direction* speed * Time.deltaTime;
        if (transform.position.x < Left.position.x)
        {
            Destroy(gameObject);
        }
       
    }
}
