using UnityEngine;

public class ChestTrigger : MonoBehaviour
{
    public FinishUI finishUI;

    private bool playerInRange = false; // 🔥 harus dekat dulu
    private bool opened = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player dekat peti");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    void Update()
    {
        if (!playerInRange) return;
        if (opened) return;

        // 🔥 pakai tombol E biar ga bentrok sama SPASI
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Coba buka peti...");
            Debug.Log("HasKey = " + GameManager.instance.hasKey);

            if (GameManager.instance.hasKey)
            {
                opened = true;

                Debug.Log("Peti dibuka!");
                finishUI.ShowFinish();
            }
            else
            {
                Debug.Log("Butuh kunci!");
            }
        }
    }
}