using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private float lifeTime = 2f;

    void Start()
    {

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        //transform.Translate(Vector2.up * speed * Time.deltaTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().TakeDamage(10f);
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().TakeDamage(10f);
            Destroy(gameObject);
        }

    }
}
