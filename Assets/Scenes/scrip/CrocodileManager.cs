using UnityEngine;

public class CrocodileManager : MonoBehaviour
{
    public Crocodile[] crocodiles;
    public float switchTime = 2f;

    private bool state = false;

    void Start()
    {
        InvokeRepeating("SwitchState", 0f, switchTime);
    }

    void SwitchState()
    {
        state = !state;

        for (int i = 0; i < crocodiles.Length; i++)
        {
            // 🔥 SELANG SELING
            if (i % 2 == 0)
                crocodiles[i].SetState(state);
            else
                crocodiles[i].SetState(!state);
        }
    }
}