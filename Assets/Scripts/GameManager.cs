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

    public int score { get; private set; }

    private float elapsedTime = 0f;
    private int highScore;

    [Header("Game State")]
    public bool isGameOver;

    [Header("Increasing Difficulty")]
    [SerializeField] int difficultyMilestone = 200;
    [SerializeField] int maxDifficulty = 5;
    public int difficultyLevel { get; private set; }
    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        isGameOver = false;

        difficultyLevel = 1;

        gameOverPanel.SetActive(false);

        highScore = PlayerPrefs.GetInt("HighScore", 0);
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

        IncreaseDifficulty();
    }

    public void GameOver()
    {
        isGameOver = true;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        highScoreText.text = $"High Score: {highScore}";
        gameOverPanel.SetActive(true);
    }
    void IncreaseDifficulty()
    {
        difficultyLevel = Mathf.Min((score / difficultyMilestone) + 1, maxDifficulty);
    }
}