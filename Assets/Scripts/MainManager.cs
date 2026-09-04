using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    private int highScore;

    private void Update()
    {
        ShowHighScore();
    }
    void ShowHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore");
        highScoreText.text = $"High Score: {highScore}";
    }
}
