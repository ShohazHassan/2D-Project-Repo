using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public float thrustForce = 1f;
    public float maxSpeed = 5f;
    public float scoreMultiplier = 10f;

    public GameObject borders;

    public ParticleSystem explosionEffect;

    public UIDocument uiDocument;

    public InputAction moveForward;
    public InputAction lookPosition;

    public AudioClip wingsFlap;

    private float elapsedTime = 0f;
    private float score = 0f;
    private float highScore;

    public bool resetHighScore;

    private Label scoreText;
    private Label highScoreText;
    private Button restartButton;

    Rigidbody2D rb;
    Animator anim;
    AudioSource audioSource;
    public CameraShake cameraShake;
    // Start is called before the first frame update
    void Start()
    {
        if (resetHighScore)
        {
            ResetHighScore();
        }

        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();

        highScore = PlayerPrefs.GetFloat("HighScore", 0f);

        moveForward.Enable();
        lookPosition.Enable();

        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");

        restartButton.clicked += ReloadScene;

        rb = GetComponent<Rigidbody2D>();
        restartButton.style.display = DisplayStyle.None;
        highScoreText.style.display = DisplayStyle.None;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        UpdateScore();
    }

    void MovePlayer()
    {
        if (moveForward.IsPressed())
        {
            // Calculate mouse direction
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(lookPosition.ReadValue<Vector2>());
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;

            // Move in mouse Direction
            rb.AddForce(direction * thrustForce);

            // Clamp the speed
            if (rb.velocity.magnitude > maxSpeed)
            {
                rb.velocity = rb.velocity.normalized * maxSpeed;
            }
        }

        //if (Mouse.current.leftButton.wasPressedThisFrame)
        //{
        //    boosterFlame.SetActive(true);
        //}
        //else if (Mouse.current.leftButton.wasReleasedThisFrame)
        //{
        //    boosterFlame.SetActive(false);
        //}

        if (rb.velocity.magnitude > 1)
        {
            anim.SetBool("isFlapping", true);
        }
        else
        {
            anim.SetBool("isFlapping", false);
        }
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;

        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);

        scoreText.text = "Score: " + score;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        StartCoroutine(cameraShake.Shake(0.15f, 0.3f));
        Instantiate(explosionEffect, transform.position, transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetFloat("HighScore", highScore);
            PlayerPrefs.Save();
        }

        ShowHighScore();

        Destroy(gameObject, 0.05f);
        borders.SetActive(false);
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ShowHighScore()
    {
        highScoreText.text = $"High Score: {highScore}";
        highScoreText.style.display = DisplayStyle.Flex;
    }

    private void ResetHighScore()
    {
        PlayerPrefs.SetFloat("HighScore", 0);
    }

    public void PlayFlapSound()
    {
        audioSource.PlayOneShot(wingsFlap);
    }
}
