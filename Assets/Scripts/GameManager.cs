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
    private VisualElement healthBar;
    private VisualElement healthBarMask;
    private VisualElement healthBarFill;
    private VisualElement instructionsPanel;
    private Button restartButton;
    private Button quitButton;
    private Button playButton;
    private Button instructionsButton;

    [SerializeField] List<Color> colors = new List<Color> { Color.green, Color.yellow, Color.red };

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
            healthBar.style.display = DisplayStyle.None;
            instructionsPanel.style.display = DisplayStyle.None;
            restartButton.style.display = DisplayStyle.None;
            scoreText.style.display = DisplayStyle.None;
            highScoreText.style.display = DisplayStyle.Flex;
            healthBarFill.style.unityBackgroundImageTintColor = colors[0];

            ShowHighScore();
        }

        playerController.HealthChanged += UpdateHealthUI;

        restartButton.clicked += ReloadScene;
        quitButton.clicked += QuitGame;
        playButton.clicked += PlayGame;
        instructionsButton.clicked += ShowInstructions;
    }

    private void Update()
    {
        if (!isGameOver && playerController.isActiveAndEnabled)
        {
            UpdateScore();
            ChangeHealthBarColor();
        }
    }

    void FindUIObjects()
    {
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        playButton = uiDocument.rootVisualElement.Q<Button>("PlayButton");
        quitButton = uiDocument.rootVisualElement.Q<Button>("QuitButton");
        instructionsButton = uiDocument.rootVisualElement.Q<Button>("InstructionsButton");
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");
        healthLabel = uiDocument.rootVisualElement.Q<Label>("HealthLabel");
        healthBarMask = uiDocument.rootVisualElement.Q<VisualElement>("HealthBarMask");
        healthBarFill = uiDocument.rootVisualElement.Q<VisualElement>("HealthBarFill");
        healthBar = uiDocument.rootVisualElement.Q<VisualElement>("HealthBarBackground");
        instructionsPanel = uiDocument.rootVisualElement.Q<VisualElement>("InstructionsPanel");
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

    void ShowInstructions()
    {
        instructionsPanel.style.display = DisplayStyle.Flex;
        highScoreText.style.display = DisplayStyle.None;
        playButton.style.display = DisplayStyle.None;
        quitButton.style.display = DisplayStyle.None;
        instructionsButton.style.display = DisplayStyle.None;
        scoreText.style.display = DisplayStyle.None;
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
        healthBar.style.display = DisplayStyle.Flex;
        highScoreText.style.display = DisplayStyle.None;
    }

    private void ResetHighScore()
    {
        PlayerPrefs.SetFloat("HighScore", 0);
        PlayerPrefs.Save();
    }

    void UpdateHealthUI()
    {
        float healthRatio = (float)playerController.health / playerController.maxHealth;
        float healthPercent = Mathf.Lerp(6, 94, healthRatio);
        healthBarMask.style.width = Length.Percent(healthPercent);
        healthLabel.text = $"{playerController.health:F0}/{playerController.maxHealth:F0}";
    }

    void ChangeHealthBarColor()
    {
        if (playerController.health < playerController.maxHealth * 0.25)
        {
            healthBarFill.style.unityBackgroundImageTintColor = colors[2];
        }
        else if (playerController.health < playerController.maxHealth / 2)
        {
            healthBarFill.style.unityBackgroundImageTintColor = colors[1];
        }
        else
        {
            healthBarFill.style.unityBackgroundImageTintColor = colors[0];
        }
    }
}
