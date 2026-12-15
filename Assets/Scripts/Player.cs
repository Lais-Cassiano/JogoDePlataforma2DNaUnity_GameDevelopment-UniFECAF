using UnityEngine;

public class Player : MonoBehaviour
{

    public float speed;
    public float runSpeed;
    public float jump;
    public bool canTakeDamage = true;

    private float move;
    private bool isOnFloor;
    private bool isMoving;
    private bool isOnLadder;
    private float originalGravity;
    private float damageTimer;
    private float damageCooldown = 1.5f;
    private float damageAnimationDuration = 1f;

    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;

    private AudioSource jumpSound;
    private AudioSource damageSound;
    private AudioSource enemyDeathSound;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jumpSound = GameObject.Find("JumpSound").GetComponent<AudioSource>();
        damageSound = GameObject.Find("DamageSound").GetComponent<AudioSource>();
        enemyDeathSound = GameObject.Find("EnemyDeathSound").GetComponent<AudioSource>();

        // Guarda a gravidade original
        originalGravity = rb.gravityScale;
    }


    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxis("Horizontal");

        // Verificar se o jogador está correndo
        float currentSpeed = speed;

        if (Input.GetKey(KeyCode.LeftShift) && isOnFloor && !isOnLadder)
        {
            currentSpeed = runSpeed;
        }


        // Verificar se o jogador está escalando
        if (isOnLadder)
        {
            rb.gravityScale = 0;

            float climb = Input.GetAxisRaw("Vertical");

            // Permite a movimentação vertical na escada
            rb.linearVelocity = new Vector2(move * speed, climb * speed);
        }
        else
        {
            rb.gravityScale = originalGravity;

            rb.linearVelocity = new Vector2(move * currentSpeed, rb.linearVelocityY);
        }


        if (Input.GetButtonDown("Jump") && isOnFloor && !isOnLadder)
        {
            rb.AddForce(new Vector2(rb.linearVelocityX, jump));
            isOnFloor = false;
            jumpSound.Play();
        }


        if (move > 0)
        {
            isMoving = true;
            sprite.flipX = false;
        }
        else if (move < 0)
        {
            isMoving = true;
            sprite.flipX = true;
        }
        else
        {
            isMoving = false;
        }

        anim.SetBool("isMoving", isMoving);
        anim.SetBool("isOnFloor", isOnFloor);

        // Controla as animações de subida e descida do pulo
        bool isJumping = !isOnFloor && !isOnLadder;

        anim.SetBool("isJumpingUp", isJumping && rb.linearVelocityY > 0.1f);
        anim.SetBool("isJumpingDown", isJumping && rb.linearVelocityY <= 0.1f);


        // Controla o intervalo entre danos
        if (!canTakeDamage)
        {
            damageTimer += Time.deltaTime;

            if (damageTimer >= damageCooldown)
            {
                canTakeDamage = true;
                damageTimer = 0;
            }
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isOnFloor = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ladder")
        {
            isOnLadder = true;
        }

        if (collision.gameObject.tag == "Enemy")
        {
            Collider2D playerCollider = GetComponent<Collider2D>();

            // Verificar se o jogador está caindo sobre o inimigo
            if (rb.linearVelocityY < 0 &&
                playerCollider.bounds.min.y > collision.bounds.center.y)
            {
                enemyDeathSound.Play();
                Destroy(collision.gameObject);

                // Impulsionar o jogador para cima após derrotar o inimigo
                rb.linearVelocity = new Vector2(rb.linearVelocityX, 5f);

            }
            else
            {
                if (canTakeDamage)
                {
                    GameManager.TakeDamage();
                    damageSound.Play();

                    // Ativa a animação de dano
                    StartCoroutine(DamageAnimation());

                    canTakeDamage = false;
                    damageTimer = 0;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ladder")
        {
            isOnLadder = false;
        }
    }


    // Controlar a duração da animação de dano
    public System.Collections.IEnumerator DamageAnimation()
    {
        anim.SetBool("isTakingDamage", true);

        yield return new WaitForSeconds(damageAnimationDuration);

        anim.SetBool("isTakingDamage", false);
    }

    public void ResetDamageTimer()
    {
        damageTimer = 0;
    }

    public void PlayDamageSound()
    {
        damageSound.Play();
    }
}
