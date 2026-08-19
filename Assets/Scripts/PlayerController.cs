using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [Header("Player Movement And Health")]
    public float thrustForce = 1f;
    public float maxSpeed = 5f;

    public float health;

    public float maxHealth;
    public float healthDecreaseRate;

    public GameObject borders;

    [Header("Effects")]
    public ParticleSystem explosionEffect;


    [Header("Input")]
    public InputAction moveForward;
    public InputAction lookPosition;

    [Header("Audio")]
    public AudioClip wingsFlap;
    public AudioClip collect;
    private float startPitch;

    [Header("Required Components")]
    Rigidbody2D rb;
    Animator anim;
    AudioSource audioSource;
    public CameraShake cameraShake;

    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;

        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();

        startPitch = audioSource.pitch;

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

        HealthChanged?.Invoke();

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
            audioSource.pitch = 1;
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
        audioSource.pitch = startPitch;
        audioSource.PlayOneShot(wingsFlap);
    }
}
