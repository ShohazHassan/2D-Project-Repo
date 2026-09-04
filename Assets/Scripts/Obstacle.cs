using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.5f;
    public float maxSize = 2.0f;
    public float speed = 150f;

    public GameObject indicator;

    public AudioClip screech;
    public AudioClip flyby;

    Rigidbody2D rb;
    GameObject player;
    AudioSource audioSource;
    Renderer rd;

    bool hasEnteredScreen;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        float randomSize = Random.Range(minSize, maxSize);

        transform.localScale = new Vector3(randomSize, randomSize, 1);

        if (player != null)
        {
            Vector2 direction = (player.transform.position - transform.position).normalized;

            transform.up = direction;
        }
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        ShowWarning();

        rb.velocity = transform.up * speed;

        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        if (rb.velocity.magnitude > speed)
        {
            rb.velocity = rb.velocity.normalized * speed;
        }

        if (distanceToPlayer <= 3)
        {
            audioSource.pitch = Random.Range(0.8f, 1.3f);
            audioSource.PlayOneShot(flyby);
        }

        DestroyOutOfBounds();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            audioSource.PlayOneShot(screech);
        }
    }

    void ShowWarning()
    {
        float buffer = 30f;
        Camera cam = Camera.main;

        Vector3 screenPos = cam.WorldToScreenPoint(transform.position);

        bool isOnscreen = screenPos.x >= 0 && screenPos.x <= Screen.width && screenPos.y >= 0 && screenPos.y <= Screen.height;

        if (isOnscreen)
        {
            hasEnteredScreen = true;
            indicator.SetActive(false);
            return;
        }

        if (!hasEnteredScreen)
        {
            indicator.SetActive(true);

            if (screenPos.z < 0)
            {
                screenPos.x = Screen.width - screenPos.x;
                screenPos.y = Screen.height - screenPos.y;
            }

            screenPos.x = Mathf.Clamp(screenPos.x, buffer, Screen.width - buffer);
            screenPos.y = Mathf.Clamp(screenPos.y, buffer, Screen.height - buffer);

            screenPos.z = Mathf.Abs(cam.ScreenToWorldPoint(indicator.transform.position).z);

            indicator.transform.position = cam.ScreenToWorldPoint(screenPos);

            Vector3 direction = player.transform.position - transform.position;
            direction.z = 0;

            //float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            //indicator.transform.rotation = Quaternion.Euler(0, 0, angle);

            indicator.transform.up = transform.up;
        }
    }

    void DestroyOutOfBounds()
    {
        Camera cam = Camera.main;

        Vector3 screenPos = cam.WorldToScreenPoint(transform.position);

        bool isOffScreen = screenPos.x < 0 || screenPos.x > Screen.width || screenPos.y < 0 || screenPos.y > Screen.height;

        if (isOffScreen && hasEnteredScreen)
        {
            Destroy(gameObject, 1f);
        }
    }
}
