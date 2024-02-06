using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class ScoreSystem : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public static int scoreValue = 0;
    private float _timer;

    void Start()
    {
        scoreText = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime;
        // scoreValue += Mathf.RoundToInt(_timer * 10);
        scoreText.text = "Score: " + scoreValue;
    }

        // Method to increase the score
    public void IncreaseScore(int amount)
    {
        scoreValue += amount;
        scoreText.text = "Score: " + scoreValue;
    }
}