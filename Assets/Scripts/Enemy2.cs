using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    public GameObject player;
    public float speed = 3f;
    private Rigidbody2D rb;
    [SerializeField] private GameObject bulletPrefab;
    private float bulletSpeed = 10f;
    [SerializeField] private GameObject healthBar;

    private float health = 100f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (player == null) return;
        

        rb.linearVelocity = (player.transform.position - transform.position).normalized * speed;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        healthBar.transform.localScale = new Vector3(health / 100f, healthBar.transform.localScale.y, healthBar.transform.localScale.z);
        if (health <= 0f)
        {
            Die();
        }
        Debug.Log($"Enemy took {damage} damage, remaining health: {health}");
    }

    public void Die()
    {
        Destroy(gameObject);
        player.GetComponent<Player>().experience += 10f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Distance"))
        {
            speed = 0f;
            Vector2 direction = (player.transform.position - transform.position).normalized;

            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            rb.linearVelocity = direction * bulletSpeed;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Distance"))
        {
            speed = 3f;
        }
    }

}
