using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController playerController;
    public SpawnManager spawnManager;

    [Header("UI")]
    public GameObject gameOverPanel;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Score System")]
    public float scoreMultiplier = 10f;

    private float elapsedTime = 0f;
    private float score = 0f;
    private float highScore;

    public bool resetHighScore;

    [Header("Game State")]
    public bool isGameOver;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        isGameOver = false;

        if (resetHighScore)
        {
            ResetHighScore();
        }

        gameOverPanel.SetActive(false);

        highScore = PlayerPrefs.GetFloat("HighScore", 0f);
    }

    private void Update()
    {
        if (!isGameOver && playerController.isActiveAndEnabled)
        {
            UpdateScore();
        }
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;

        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);

        scoreText.text = $"Score: {score}";
    }

    public void GameOver()
    {
        isGameOver = true;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetFloat("HighScore", highScore);
            PlayerPrefs.Save();
        }

        highScoreText.text = $"High Score: {highScore}";
        gameOverPanel.SetActive(true);
    }

    private void ResetHighScore()
    {
        PlayerPrefs.SetFloat("HighScore", 0);
        PlayerPrefs.Save();
    }
}