using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Insects : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;

    public float healthToAdd;

    private bool canChangeDirection;

    private Rigidbody2D rb;
    GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindWithTag("Player");

        Vector2 direction = (Camera.main.transform.position - transform.position).normalized;
        transform.up = direction;

        canChangeDirection = true;
    }
    private void Update()
    {
        if (canChangeDirection)
        {
            canChangeDirection = false;

            StartCoroutine(ChangeDirection());
        }
    }
    void FixedUpdate()
    {
        rb.velocity = transform.up * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            IncreasePlayerHealth();
            Destroy(gameObject);
        }
    }

    void IncreasePlayerHealth()
    {
        if (player == null)
            return;

        PlayerController playerScript = player.GetComponent<PlayerController>();

        if (playerScript.health >= playerScript.maxHealth)
        {
            Debug.Log("Health is already full");
            return;
        }

        float healthNeeded = Mathf.RoundToInt(playerScript.maxHealth - playerScript.health);
        float healthAdded = Mathf.Min(healthToAdd, healthNeeded);

        playerScript.health += healthAdded;

        Debug.Log($"Health added {healthAdded} while needed {healthNeeded}");
    }

    IEnumerator ChangeDirection()
    {
        yield return new WaitForSeconds(1f);

        float turnAmount = Random.Range(-90f, 90f);
        float z = transform.eulerAngles.z + turnAmount;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, z);

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation,rotationSpeed * Time.deltaTime);

            yield return null;
        }

        yield return new WaitForSeconds(Random.Range(1f, 3f));

        canChangeDirection = true;
    }
}
