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

    public float health;

    public float maxHealth;
    public float healthDecreaseRate;

    public GameObject borders;

    public ParticleSystem explosionEffect;

    public UIDocument uiDocument;

    public InputAction moveForward;
    public InputAction lookPosition;

    public AudioClip wingsFlap;
    public AudioClip collect;

    private float elapsedTime = 0f;
    private float score = 0f;
    private float highScore;
    private float startPitch;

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

        health = maxHealth;

        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();

        startPitch = audioSource.pitch;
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

        Debug.Log(startPitch);
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;

        MovePlayer();
        UpdateScore();
        DecreaseHealth();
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

    void DecreaseHealth()
    {
        health -= healthDecreaseRate * Time.deltaTime;

        if (health <= 0)
        {
            Die();
        }
    }

    void UpdateScore()
    {
        //elapsedTime += Time.deltaTime;

        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);

        scoreText.text = "Score: " + score;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
        }
        else if (collision.gameObject.CompareTag("Insect"))
        {
            audioSource.pitch = 1;
            audioSource.PlayOneShot(collect);
            audioSource.pitch = startPitch;
        }
    }

    void Die()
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

        Destroy(gameObject);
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
