using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager gameManager;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI coinText;
    public float timer = 300f;
    private float time = 0f;
    private int coins = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if (time >= 1f)
        {
            time = 0f;

            if (timer > 0f)
            {
                timer--;
                UpdateTime();
            }
        }
    }

    public void AddCoin()
    {
        coins++;
        UpdateCoins();
    }

    void UpdateTime()
    {
        timerText.text = "TIME " + timer.ToString();
    }

    void UpdateCoins()
    {
        coinText.text = coins.ToString();
    }
}
