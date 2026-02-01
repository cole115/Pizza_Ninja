using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Obstacle_Pigeon : MonoBehaviour
{
    bool inCamera = false;

    Rigidbody2D rb;
    float speed = 10.0f;

    float attackCool = 0.5f;
    bool attacked;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (inCamera)
        {
            rb.velocity = -transform.right * speed;
        }
        if (attacked)
        {
            attackCool -= Time.deltaTime;
            if (attackCool <= 0)
            {
                attacked = false;
                attackCool = 0.5f;
            }

        }

    }


    private void OnBecameVisible()
    {
        inCamera = true;

    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.Instance.isGameOver)
        {
            if (collision.gameObject.CompareTag("Player") && !attacked)
            {
                GameManager.Instance.ChangeHealth(-100);
                attacked = true;
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Item") && !!collision.gameObject.CompareTag("CameraEdge"))
            Destroy(this.gameObject);
    }



}
