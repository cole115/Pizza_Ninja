using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Enemy_Tomato : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sprite;
    CapsuleCollider2D col;
    Animator anim;
   
    Transform enemyPosition;
    Transform firePosition;
    public GameObject bulletPrefab;
    EnemyBullets bullets;

    int horizontal = 1;
    float moveSpeed = 16.0f;
    float moveCooltime = 1.0f;
    float attackCooltime = 0.7f;

    bool isMoving = false;
    bool isAttackCool = false;


    int HP;

    Vector2 itemSpawnPoint;
    public GameObject pizzaSlicePrefab;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        enemyPosition = GetComponent<Transform>();

        col = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();


        firePosition = transform.GetChild(0);
        if(bulletPrefab != null )
            bullets = bulletPrefab.GetComponent<EnemyBullets>();


    }

    private void Start()
    {
        HP = 100;
    }
    private void Update()
    {
        if(HP<=0)
        {
            StartCoroutine(DeathCoroutine());
        }
        if(!isMoving)
        {
            StartCoroutine(MoveCoroutine());
            BodyInversion();
            horizontal *= -1;
            firePosition.position = enemyPosition.position + new Vector3(-2.0f * horizontal, 0, 0);
        }
        Attack();

        itemSpawnPoint = transform.position;
    }

    IEnumerator MoveCoroutine()
    {
        rb.velocity = new Vector2(moveSpeed * horizontal, 0);
        isMoving = true;
        //horizontal *= -1;

        yield return new WaitForSeconds(moveCooltime);

        isMoving = false;
    }

    private void BodyInversion()
    {
        if (horizontal > 0)
            sprite.flipX = false;
        else
            sprite.flipX = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!GameManager.Instance.isGameOver)
        { 
            if (collision.gameObject.CompareTag("Player"))
                GameManager.Instance.ChangeHealth(-200);

            if (collision.collider.CompareTag("Attack/Player"))
            {
                AudioManager.Instance.PlayEnemyHit();
                HP -= 100;
            }
        }
    } 
    
    
    private void Attack()
    {
        if(!isAttackCool)
        {
            anim.SetTrigger("isAttack");
            bullets.horizontal = this.horizontal * -1;
            Instantiate(bulletPrefab, firePosition.position, Quaternion.identity);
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
