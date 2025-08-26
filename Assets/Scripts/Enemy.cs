using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject player;
    public float speed = 3f;
    private Rigidbody2D rb;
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
        //transform.Translate((player.position - transform.position).normalized * speed * Time.deltaTime, Space.World);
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
        if (player == null) return;


        if (collision.gameObject.CompareTag("Player"))
        {
            player.GetComponent<Player>().TakeDamage(10f);
        }
    }

}
