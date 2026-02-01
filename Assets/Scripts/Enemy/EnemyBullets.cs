using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullets : MonoBehaviour
{
    Rigidbody2D rb;

    BoxCollider2D col;
    Animator anim;

    float bulletSpeed = 30.0f;
    public int horizontal = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        col = GetComponent<BoxCollider2D>();
    }
     
    private void Start()
    {
        rb.velocity = transform.right * bulletSpeed * horizontal;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.Instance.isGameOver && collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.ChangeHealth(-200);
            StartCoroutine(DestroyCoroutine());
        }
        else
            Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Item"))
            Destroy(this.gameObject);

    }

    IEnumerator DestroyCoroutine()
    {
        rb.velocity = Vector2.zero;
        anim.SetTrigger("OnDestroy");

        col.enabled = false;
        yield return new WaitForSeconds(0.2f);

        Destroy(this.gameObject);
    }

}
