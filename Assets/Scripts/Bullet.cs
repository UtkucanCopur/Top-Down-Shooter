using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float speed = 10f;
    private float lifeTime = 2f;

    void Start()
    {
        
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(20f);
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Enemy2"))
        {
            collision.gameObject.GetComponent<Enemy2>().TakeDamage(20f);
            Destroy(gameObject);
        }

    }



}
