using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Cola : MonoBehaviour
{
    Rigidbody2D rb;                 // 적의 rigidbody

    SpriteRenderer sprite;          // 적의 spriteRen

    CapsuleCollider2D col;
    Animator anim;

    int horizontal = 1;
    public int moveDirection = 1;
    float moveSpeed = 16.0f;
    public float moveCooltime = 1.0f;

    bool isMoving = false;

    float attackCooltime = 0.2f;
    float currentCool = 1.0f;
    bool isAttackCool = false;


    int HP;

    Vector2 itemSpawnPoint;
    public GameObject pizzaSlicePrefab;


    private void Awake()        // 나중에 onenable로 바꾸기
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        
        col = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();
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
        if (!isMoving)
        {
            
            StartCoroutine(MoveCoroutine());
            //Attack();
            BodyInversion();
            horizontal *= -1;

        }

        itemSpawnPoint = transform.position;


        if (currentCool > 0 && isAttackCool)
            currentCool -= Time.deltaTime;
        else
        {
            isAttackCool = false;
            currentCool = attackCooltime;
        }
        
    }

    IEnumerator MoveCoroutine()
    {
        //rb.AddForce(Vector2.right * moveDirection * moveSpeed, ForceMode2D.Impulse);
        rb.velocity = new Vector2(moveSpeed * moveDirection, 0);
        isMoving = true;
        moveDirection *= -1;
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
            if (collision.gameObject.CompareTag("Player") && !isAttackCool)
            {
                GameManager.Instance.ChangeHealth(-200);
                isAttackCool = true;
            }
        }
        
        
        if (collision.collider.CompareTag("Attack/Player") )
        {
            AudioManager.Instance.PlayEnemyHit();
            HP -= 100;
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
