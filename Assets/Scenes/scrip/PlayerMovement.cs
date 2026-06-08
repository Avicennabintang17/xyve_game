using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool isGrounded;
    public bool canMove = true;

    [Header("Health")]
    public float maxHealth = 3f;
    public float currentHealth;

    private float fallStartY;
    private bool hasStartedFalling = false;

    [Header("Sprite")]
    public Sprite front;
    public Sprite back;
    public Sprite left;
    public Sprite right;

    [Header("Attack")]
    public float attackRange = 1f;

    // 🔊 AUDIO
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip damageSound;
    public AudioClip attackSound;
    public AudioClip gameOverSound;

    // 💀 GAME OVER UI
    public GameOverUI gameOverUI;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;
    }

    void Update()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Move();
        Jump();
        Attack();
        DetectFall();
    }

    // ================== GERAK ==================
    void Move()
    {
        float move = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        if (move > 0)
            sr.sprite = right;
        else if (move < 0)
            sr.sprite = left;
    }

    // ================== LOMPAT ==================
    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            sr.sprite = front;

            if (audioSource != null && jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }
    }

    // ================== SERANG ==================
    void Attack()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (audioSource != null && attackSound != null)
                audioSource.PlayOneShot(attackSound);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    WizardEnemy enemy = hit.GetComponent<WizardEnemy>();

                    if (enemy != null)
                    {
                        enemy.TakeDamage(0.5f);
                        Debug.Log("Musuh kena hit!");
                    }
                }
            }
        }
    }

    // ================== DETEKSI JATUH ==================
    void DetectFall()
    {
        if (rb.linearVelocity.y < -0.1f && !isGrounded)
        {
            if (!hasStartedFalling)
            {
                fallStartY = transform.position.y;
                hasStartedFalling = true;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

            sr.sprite = back;

            if (hasStartedFalling)
            {
                float fallDistance = fallStartY - transform.position.y;

                if (fallDistance > 3f)
                {
                    TakeDamage(1.5f);
                    Debug.Log("Jatuh keras! HP berkurang");
                }
            }

            hasStartedFalling = false;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    // ================== DAMAGE ==================
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (audioSource != null && damageSound != null)
            audioSource.PlayOneShot(damageSound);

        Debug.Log("HP sekarang: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // ================== MATI ==================
    void Die()
    {
        Debug.Log("Player mati!");

        canMove = false;
        rb.linearVelocity = Vector2.zero;

        // 🔊 SOUND GAME OVER
        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        // 💀 TAMPILKAN UI
        if (gameOverUI != null)
            gameOverUI.ShowGameOver();
    }

    // ================== DEBUG ==================
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}