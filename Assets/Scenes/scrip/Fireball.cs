using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 6f;
    public float damage = 0.5f;

    private Vector2 direction;

    // 🔥 DIPANGGIL DARI WIZARD
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Nabrak: " + other.name);

        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();

            if (player != null)
            {
                player.TakeDamage(damage);
                Debug.Log("KENA PLAYER!");
            }

            Destroy(gameObject);
        }

        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}