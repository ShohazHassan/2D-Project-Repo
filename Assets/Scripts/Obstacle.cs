using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.5f;
    public float maxSize = 2.0f;
    public float minSpeed = 50f;
    public float maxSpeed = 150f;
    public float maxSpinSpeed = 10f;

    public GameObject bounceEffectPrefab;

    public AudioClip screech;
    public AudioClip flyby;

    Rigidbody2D rb;
    GameObject player;
    AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        float randomSize = Random.Range(minSize, maxSize);

        transform.localScale = new Vector3(randomSize, randomSize, 1);
        rb.mass *= randomSize;

        float randomSpeed = Random.Range(minSpeed, maxSpeed);

        if (player != null)
        {
            Vector2 direction = (player.transform.position - transform.position).normalized;

            transform.up = direction;

            rb.AddForce(direction * randomSpeed);
        }
        else
        {
            return;
        }
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        if (rb.velocity.magnitude > maxSpeed)
        {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }

        if (distanceToPlayer <= 3)
        {
            audioSource.pitch = Random.Range(0.8f, 1.3f);
            audioSource.PlayOneShot(flyby);
        }
    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        audioSource.PlayOneShot(screech);
    //    }

    //    Vector2 contactPoint = collision.GetContact(0).point;
    //    GameObject bounceEffect = Instantiate(bounceEffectPrefab, contactPoint, Quaternion.identity);

    //    bounceEffect.transform.localScale *= rb.velocity.magnitude;

    //    Destroy(bounceEffect, 1f);
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            audioSource.PlayOneShot(screech);
        }
        GameObject bounceEffect = Instantiate(bounceEffectPrefab, transform.position, Quaternion.identity);

        bounceEffect.transform.localScale *= rb.velocity.magnitude;

        Destroy(bounceEffect, 1f);

    }
}
