using UnityEngine;

public class WizardEnemy : MonoBehaviour
{
    public GameObject fireballPrefab;
    public Transform firePoint;

    public float attackDelay = 2f;
    private float timer;

    private Transform player;
    private Vector3 originalScale;

    // 🔥 OPTIONAL EFFECT
    public AudioClip deathSound;
    public GameObject deathEffect;

    void Start()
    {
        originalScale = transform.localScale;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        // 🔥 HADAP PLAYER (AMAN SCALE)
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
        else
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);

        timer += Time.deltaTime;

        if (timer >= attackDelay)
        {
            Attack();
            timer = 0f;
        }
    }

    void Attack()
    {
        if (fireballPrefab == null || firePoint == null) return;

        GameObject fb = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);

        Vector2 dir = (player.position - firePoint.position).normalized;

        Fireball fireball = fb.GetComponent<Fireball>();
        if (fireball != null)
        {
            fireball.SetDirection(dir);
        }

        Debug.Log("Wizard menyerang!");
    }

    // 💥 ONE HIT MATI
    public void TakeDamage(float damage)
    {
        Debug.Log("Wizard kena hit!");

        Die();
    }

    void Die()
    {
        Debug.Log("Musuh mati!");

        // 🔊 SOUND MATI
        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

        // 💥 EFEK MATI
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}