using UnityEngine;

public class Crocodile : MonoBehaviour
{
    public Sprite openSprite;
    public Sprite closedSprite;

    private SpriteRenderer sr;

    public bool isOpen = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateSprite();
    }

    public void SetState(bool open)
    {
        isOpen = open;
        UpdateSprite();
    }

    void UpdateSprite()
    {
        if (isOpen)
            sr.sprite = openSprite;
        else
            sr.sprite = closedSprite;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && isOpen)
        {
            PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();

            if (player != null)
            {
                player.SendMessage("TakeDamage", 2f); // 💥 damage 2
            }
        }
    }
}