using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    public UIDocument uiDocument;

    private Label scoreText;
    private Label highScoreText;
    private Label healthLabel;
    private VisualElement healthBarMask;
    private Button restartButton;
    private Button quitButton;
    private Button playButton;

    public PlayerController playerController;
    public SpawnManager spawnManager;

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
        playerController.enabled = false;
        spawnManager.enabled = false;

        isGameOver = false;

        if (resetHighScore)
        {
            ResetHighScore();
        }

        highScore = PlayerPrefs.GetFloat("HighScore", 0f);

        FindUIObjects();

        if (!isGameOver)
        {
            restartButton.style.display = DisplayStyle.None;
            scoreText.style.display = DisplayStyle.None;
            highScoreText.style.display = DisplayStyle.Flex;

            ShowHighScore();
        }

        playerController.HealthChanged += UpdateHealthUI;

        restartButton.clicked += ReloadScene;
        quitButton.clicked += QuitGame;
        playButton.clicked += PlayGame;
    }

    private void Update()
    {
        if (!isGameOver && playerController.isActiveAndEnabled)
        {
            UpdateScore();
        }
    }

    void FindUIObjects()
    {
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        playButton = uiDocument.rootVisualElement.Q<Button>("PlayButton");
        quitButton = uiDocument.rootVisualElement.Q<Button>("QuitButton");
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");
        healthLabel = uiDocument.rootVisualElement.Q<Label>("HealthLabel");
        healthBarMask = uiDocument.rootVisualElement.Q<VisualElement>("HealthBarMask");

    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;

        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);

        scoreText.text = "Score: " + score;
    }
    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
    void ShowHighScore()
    {
        highScoreText.text = $"High Score: {highScore}";
        highScoreText.style.display = DisplayStyle.Flex;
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

        restartButton.style.display = DisplayStyle.Flex;
        quitButton.style.display = DisplayStyle.Flex;
        ShowHighScore();
    }


    void PlayGame()
    {
        playerController.enabled = true;
        spawnManager.enabled = true;
        playButton.style.display = DisplayStyle.None;
        quitButton.style.display = DisplayStyle.None;
        scoreText.style.display = DisplayStyle.Flex;
        highScoreText.style.display = DisplayStyle.None;
    }

    private void ResetHighScore()
    {
        PlayerPrefs.SetFloat("HighScore", 0);
    }

    void UpdateHealthUI()
    {
        float healthRatio = (float)playerController.health / playerController.maxHealth;
        float healthPercent = Mathf.Lerp(8, 88, healthRatio);
        healthBarMask.style.width = Length.Percent(healthPercent);
        healthLabel.text = $"{playerController.health:F0}/{playerController.maxHealth:F0}";
    }

}
