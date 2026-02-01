using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rb;
    Transform firePosition;    // 쏘는 자리
    SpriteRenderer sprite;


    public AudioSource jumpSound;
    public AudioSource attackSound;
    public AudioSource hitSound;
    public AudioSource itemSound;




    [SerializeField]
    Animator[] buttonAnimator = new Animator[4];


    public GameObject bulletPrefab;


    float horizontal;       // 캐릭터 방향

    float gravity = 9.8f;   // 중력

    // 이동 변수
    public float moveSpeed = 15.0f;

    // 점프 변수
    public Transform groundCheck;      // 바닥체커
    public LayerMask groundLayer;
    public bool grounded;  //오버랩 서클의 지상감지
    public bool colGrounded;   // 콜라이더의 지상감지

    bool jumpReleased;

    float jumpForce = 40.0f;
    int jumpCount = 0;

    //float jumpDuration = 1.0f;


    int bodyDirection = 1;
    float attackCooltime = 0.8f;
    bool isAttackCool = false;


    // 플레이어 인풋 
    public bool inputLeft = false;
    public bool inputRight = false;
    public bool inputAttack = false;
    public bool inputJump = false;

    // 피격관련

    float knockbackForce = 50.0f;

    Vector2 destination;

    // 애니메이터용 bool
    bool onDamage;
    bool onAttack;
    bool onRun;
    bool onJump;



    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        rb.freezeRotation = true;
        firePosition = transform.GetChild(1);
    }

    private void TestKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) && !Input.GetKeyDown(KeyCode.RightArrow))
        {
            inputLeft = true;
            buttonAnimator[0].SetTrigger("Pressed");
        }

        if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            inputLeft = false;
            buttonAnimator[0].SetTrigger("Selected");
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) && !Input.GetKeyDown(KeyCode.LeftArrow))
        {
            inputRight = true;
            buttonAnimator[1].SetTrigger("Pressed");
        }

        if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            inputRight = false;
            buttonAnimator[1].SetTrigger("Selected");
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            inputJump = true;
            buttonAnimator[2].SetTrigger("Pressed");
        }
        if (Input.GetKeyUp(KeyCode.Z))
        {
            inputJump = false;
            buttonAnimator[2].SetTrigger("Selected");
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            inputAttack = true;
            buttonAnimator[3].SetTrigger("Pressed");
        }
        if (Input.GetKeyUp(KeyCode.X))
        {
            buttonAnimator[3].SetTrigger("Selected");
        }
    }

    private void Update()
    {
        if (GameManager.Instance.isGameOver) // 게임오버면 destroy
        {
            Destroy(this.gameObject);
        }
        if (!onDamage)      // 데미지 받으면 잠깐 입력 막기
        {
            TestKeyboardInput();
        }

        BodyInversion();    //스프라이트 방향 결정


        grounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);


        if (grounded && colGrounded)
        {
            if(!inputJump)
            jumpCount = 0;
        }

        if (inputJump && jumpReleased && (grounded || jumpCount < 2))       //아마도 inputJump가 남아있어서 착지하기 전에 미리 점프 눌러놓으면 찾지 후 강제 점프함
        {
            if(jumpCount <2)
            Jump();
        }


        if (!inputJump)
        {
            jumpReleased = true;
        }

        if (rb.velocity.y > 0 && !inputJump)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (gravity *4) * Time.deltaTime;
        }
    }


    private void FixedUpdate()
    {
        AnimationControl();


        if (!onDamage)
        {
            Move();
            Attack();

        }
        else
        {
            transform.position = Vector2.Lerp(transform.position, (Vector2)transform.position + destination, Time.deltaTime);
        }
    }

    private void Move()
    {
        if (!onDamage)
        {
            if (inputLeft && !inputRight)
            {
                horizontal = -1;
            }
            else if (inputRight && !inputLeft)
            {
                horizontal = 1;
            }
            else
            {
                horizontal = 0;
            }


            rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);

        }

    }


    private void Jump()
    {
        jumpSound.Play();
        //rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        rb.gravityScale = gravity;
        rb.velocity = Vector2.up * jumpForce;
        jumpCount++;
        jumpReleased = false;

        
     
    }

    private void BodyInversion()
    {
        if (horizontal > 0)
        {
            sprite.flipX = false;
            firePosition.localPosition = new Vector2(2.0f, 0);
            bodyDirection = 1;
        }
        else if (horizontal < 0)
        {
            sprite.flipX = true;
            firePosition.localPosition = new Vector2(-2.0f, 0);
            bodyDirection = -1;
        }
        
    }

    private void Attack()
    {
        if(!isAttackCool && inputAttack)
        {
            attackSound.Play();
            Instantiate(bulletPrefab, firePosition.position, Quaternion.Euler(0, 0, bodyDirection * -90));
            StartCoroutine(AttackCooldown());
            GameManager.Instance.ChangeHealth(-100);
            inputAttack = false;
        }
        else
            inputAttack = false;
    }

    IEnumerator AttackCooldown()
    {
        isAttackCool = true;
        yield return new WaitForSeconds(attackCooltime);
        isAttackCool = false;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("MapEdge"))
        {
            GameManager.Instance.ChangeHealth(-800);
        }
        if (collision.gameObject.CompareTag("Item"))
        {
            itemSound.Play();
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {


        if (collision.collider.CompareTag("Enemy") || collision.collider.CompareTag("Attack/Enemy") || collision.collider.CompareTag("Obstacle"))
        {
            hitSound.Play();
            Vector2 targetPos = collision.transform.position;
            int dir = transform.position.x - targetPos.x > 0 ? 1 : -1;

            destination = new Vector2(dir, 1) * knockbackForce;
            
            
            Damage();

            //Vector2.Lerp(transform.position, targetPos, dir);


            
            //rb.AddForce(new Vector2(dir, 1) * knockbackForce, ForceMode2D.Impulse);


            //StartCoroutine(ReapplyInputStates());
        }

    }


    // 땅에 들어와 있으면 true 나가면 false
    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Ground"))
        {
            colGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            colGrounded = false;
        }
    }


    public void Damage()
    {
            StartCoroutine(DamageCoroutine());
    }

    IEnumerator DamageCoroutine()
    {
        onDamage = true;
        
        sprite.color = new Color(1, 1, 1, 0.4f);
        yield return new WaitForSeconds(0.1f);
        onDamage = false;
        sprite.color = new Color(1, 1, 1, 1f);
        ResetInputStates();

    }

    void ResetInputStates()
    {
        //rb.velocity = Vector2.zero;
        inputLeft = false;
        inputRight = false;
        inputJump = false;
        inputAttack = false;

    }



    private void AnimationControl()
    {
        if (onDamage)
            anim.SetTrigger("isDamaged");
        else
        {
            if (!isAttackCool && inputAttack)
                anim.SetTrigger("isAttacking");
            else
            {
                if (!(grounded))
                    anim.SetBool("isJumping", true);
                else
                    anim.SetBool("isJumping", false);
                {


                    if (inputLeft || inputRight)
                    {
                        anim.SetBool("isRunning", true);
                    }
                    else
                    {
                        anim.SetBool("isRunning", false);
                    }
                }
            }
 


        }





    }

}
