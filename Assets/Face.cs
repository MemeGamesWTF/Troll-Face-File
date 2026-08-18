using UnityEngine;

public class Face : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private bool isHit = false;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Randomly choose left (-1) or right (1)
        int randomDirection = Random.Range(0, 2) * 2 - 1; // -1 for left, 1 for right
        moveDirection = new Vector2(randomDirection, 0);
    }

    void Update()
    {
        // Move the object in the chosen direction
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }


    }
}
