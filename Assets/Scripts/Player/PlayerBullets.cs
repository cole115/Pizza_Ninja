using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerBullets : MonoBehaviour
{
    Rigidbody2D rb;

    public int horizontal = 1;
    float bulletSpeed = 30.0f;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.velocity = transform.up * bulletSpeed * horizontal;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Obstacle"))
        {
            Destroy(this.gameObject);

        }
        

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.gameObject.CompareTag("Item"))
            Destroy(this.gameObject);
    }

}
