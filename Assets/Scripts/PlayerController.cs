using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Movement And Health")]
    public float thrustForce = 1f;
    public float maxSpeed = 5f;

    public float health;

    public float maxHealth;
    public float healthDecreaseRate;

    public GameObject borders;

    public HealthBar healthBar;

    [Header("Effects")]
    public ParticleSystem explosionEffect;


    [Header("Input")]
    public InputAction moveForward;
    public InputAction lookPosition;

    [Header("Audio")]
    public AudioClip wingsFlap;
    public AudioClip collect;

    [Header("Required Components")]
    Rigidbody2D rb;
    Animator anim;
    AudioSource audioSource;
    public CameraShake cameraShake;

    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;
        healthBar.SetMaxHealth(maxHealth);

        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();

        moveForward.Enable();
        lookPosition.Enable();

        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.isGameOver)
        {
            MovePlayer();
            DecreaseHealth();
            ClampToCamera();
        }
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

    public event System.Action HealthChanged;

    public void DecreaseHealth()
    {
        health -= healthDecreaseRate * Time.deltaTime;

        healthBar.SetHealth(health);

        if (health <= 0)
        {
            Die();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            health = 0;
            HealthChanged?.Invoke();
            Die();
        }
        else if (collision.gameObject.CompareTag("Insect"))
        {
            audioSource.PlayOneShot(collect);
        }
    }

    void Die()
    {
        StartCoroutine(cameraShake.Shake(0.15f, 0.3f));
        Instantiate(explosionEffect, transform.position, transform.rotation);

        GameManager.Instance.GameOver();

        Destroy(gameObject);
        borders.SetActive(false);
    }
    public void PlayFlapSound()
    {
        audioSource.PlayOneShot(wingsFlap);
    }

    void ClampToCamera()
    {
        Camera cam = Camera.main;

        Vector3 pos = transform.position;

        float halfCamHeight = cam.orthographicSize;
        float halfCamWidth = halfCamHeight * cam.aspect;

        float halfPlayerHeight = transform.localScale.y / 2;
        float halfPlayerWidth = transform.localScale.x / 2;

        Vector3 camPos = cam.transform.position;

        pos.x = Mathf.Clamp(pos.x, camPos.x - halfCamWidth + halfPlayerWidth, camPos.x + halfCamWidth - halfPlayerWidth);
        pos.y = Mathf.Clamp(pos.y, camPos.y - halfCamHeight + halfPlayerHeight, camPos.y + halfCamHeight - halfPlayerHeight);

        transform.position = pos;
    }
}
