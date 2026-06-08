using UnityEngine;

public class Key : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.hasKey = true;

            Debug.Log("Kunci diambil!");
            Destroy(gameObject);
        }
    }
}