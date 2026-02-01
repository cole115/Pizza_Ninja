using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;
using UnityEngine.UIElements;

public class Enemy_Pepperoni : MonoBehaviour
{
    Rigidbody2D rb;
  

    CapsuleCollider2D col;
    Animator anim;

    Transform[] firePosition = new Transform[3];
    public GameObject bulletPrefab;
    
    //EnemyBullets bullets;

    //int horizontal = 1;
    float attackCooltime = 1.0f;

    bool isAttackCool = false;

    int HP;

    Vector2 itemSpawnPoint;
    public GameObject pizzaSlicePrefab;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        col = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();


        for (int i = 0; i < firePosition.Length; i++)
            firePosition[i] = transform.GetChild(i);

        //if (bulletPrefab != null)
        //    bullets = bulletPrefab.GetComponent<EnemyBullets>();
    }

    private void Start()
    {
        HP = 100;
    }

    private void Update()
    {
        if (HP <= 0)
        {
            StartCoroutine(DeathCoroutine());
        }

        itemSpawnPoint = transform.position;

        Attack();

    }

    private void Attack()
    {
        if (!isAttackCool)
        {
            anim.SetTrigger("isAttack");
            for (int i = 0; i < firePosition.Length; i++)
            {
                Instantiate(bulletPrefab, firePosition[i].position, Quaternion.Euler(0, 0, 90 * i));
            }
            if (gameObject.activeSelf)
            {
                StartCoroutine(AttackCooldown());
            }
        }
    }

    IEnumerator AttackCooldown()
    {
        isAttackCool = true;
        yield return new WaitForSeconds(attackCooltime);
        isAttackCool = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.Instance.isGameOver)
        { 
            if(collision.gameObject.CompareTag("Player"))
                GameManager.Instance.ChangeHealth(-200);



            if (collision.collider.CompareTag("Attack/Player"))
            {
                AudioManager.Instance.PlayEnemyHit();
                HP -= 100;
            }
        }
    }



    IEnumerator DeathCoroutine()
    {
        rb.velocity = Vector2.zero;
        anim.SetTrigger("OnDestroy");

        col.enabled = false;
        yield return new WaitForSeconds(0.2f);

        Instantiate(pizzaSlicePrefab, itemSpawnPoint, Quaternion.identity);
        gameObject.SetActive(false);
    }



}