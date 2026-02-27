using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager gameManager;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI scoreText;
    public float timer = 300f;
    private float time = 0f;
    private int coins = 0;
    private int score = 0;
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
            } else if (timer == 0) {
                Debug.Log("YOU LOSE!");
            }
        }
    }

    public void AddCoin()
    {
        coins++;
        score += 100;
        UpdateCoins();
        UpdateScore();
    }

    public void AddScore()
    {
        score += 100;
        UpdateScore();
    }

    void UpdateTime()
    {
        timerText.text = "TIME " + timer.ToString();
    }

    void UpdateCoins()
    {
        coinText.text = coins.ToString();
    }

    void UpdateScore()
    {
        scoreText.text = "SCORE " + score.ToString();
    }
}
