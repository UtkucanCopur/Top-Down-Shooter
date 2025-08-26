using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject firstSkillCooldown;
    [SerializeField] private GameObject secondSkillCooldown;
    [SerializeField] private GameObject playerHealthBar;




    private Rigidbody2D rb2d;
    private Vector2 movement;
    public float moveSpeed = 5f;
    private SpriteRenderer spriteRenderer;
    private Vector2 mouseDirection;
    private List<GameObject> enemies;
    private List<GameObject> enemies2;
    private bool canuseSecondSkill = true;
    private bool canuseFirstSkill = true;
    public GameObject levelUpText;

    //PLAYER STATS  
    public float experience = 0f;
    private int level = 1;
    private float health = 100f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        firstSkillCooldown.GetComponent<RawImage>().color = new Color(255f, 0f, 0f, 0f);
        secondSkillCooldown.GetComponent<RawImage>().color = new Color(255f, 0f, 0f, 0f);
        levelUpText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        //enemy = GameObject.FindGameObjectWithTag("Enemy");
        

        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {
            Shoot();
        }
        if (Input.GetKeyDown(KeyCode.Q) && canuseFirstSkill) // First skill key
        {
            StartCoroutine(FirstSkill());
        }
        if (Input.GetKeyDown(KeyCode.E) && canuseSecondSkill) // Second skill key
        {
            enemies = new List<GameObject>(GameObject.FindGameObjectsWithTag("Enemy"));
            enemies2 = new List<GameObject>(GameObject.FindGameObjectsWithTag("Enemy2"));
            StartCoroutine(SecondSkillCoroutine());
        }

        LevelUp();

    }

    private void FixedUpdate()
    {
        rb2d.MovePosition(rb2d.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    private void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, transform.rotation);
    }

    private void Movement()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseDirection = mousePos - transform.position;

        float angle = Mathf.Atan2(mouseDirection.y, mouseDirection.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        movement = new Vector2(moveX, moveY).normalized;
    }

    


    

    private void LevelUp()
    {
        if (experience >= 100f) // Example level-up condition
        {
            level++;
            experience = 0f; // Reset experience or adjust as needed
            moveSpeed += 1f; // Increase speed or other stats
            health += 20f; // Increase health or other stats
            playerHealthBar.transform.localScale = new Vector3(
                health / 100f, 
                playerHealthBar.transform.localScale.y, 
                playerHealthBar.transform.localScale.z);
            StartCoroutine(LevelUpCoroutine());
            Debug.Log($"Level Up! New Level: {level}, Speed: {moveSpeed}");
        }
    }

    IEnumerator FirstSkill()
    {
        if (!canuseFirstSkill)
        {
            yield break; // Exit if the skill is on cooldown
        }
        canuseFirstSkill = false;
        int bulletCount = 10;
        float angleStep = 360f / bulletCount;
        firstSkillCooldown.GetComponent<RawImage>().color = new Color(255f, 0f, 0f, 255f);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep;
            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            Instantiate(bulletPrefab, transform.position, rotation);
        }

        yield return new WaitForSeconds(3f);
        canuseFirstSkill = true;
        firstSkillCooldown.GetComponent<RawImage>().color = new Color(255f, 0f, 0f, 0f);
    }

    IEnumerator SecondSkillCoroutine()
    {
        if (!canuseSecondSkill)
        {
            yield break; // Exit if the skill is on cooldown
        }
        canuseSecondSkill = false;
        moveSpeed += 5f;
        spriteRenderer.color = new Color(1f, 1f, 1f, 0.2f);
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.GetComponent<Enemy>().speed = 0f; // Stop enemy movement
            }
        }
        foreach (GameObject enemy in enemies2)
        {
            if (enemy != null)
            {
                enemy.GetComponent<Enemy2>().speed = 0f; // Stop enemy movement
            }
        }
        secondSkillCooldown.GetComponent<RawImage>().color = new Color(255f, 0f, 0f, 255f);
        //enemy.GetComponent<Enemy>().speed = 0f;
        yield return new WaitForSeconds(3f);
        moveSpeed -= 5f;
        spriteRenderer.color = new Color(255, 255, 255, 1f);
        //enemy.GetComponent<Enemy>().speed = 3f;
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.GetComponent<Enemy>().speed = 3f; // Resume enemy movement
            }
        }
        foreach (GameObject enemy in enemies2)
        {
            if (enemy != null)
            {
                enemy.GetComponent<Enemy2>().speed = 3f; // Resume enemy movement
            }
        }
        yield return new WaitForSeconds(10f);
        secondSkillCooldown.GetComponent<RawImage>().color = new Color(255f, 0f, 0f, 0f);
        canuseSecondSkill = true;
    }

    IEnumerator LevelUpCoroutine()
    {
        levelUpText.SetActive(true);
        yield return new WaitForSeconds(2f);
        levelUpText.SetActive(false);
    }
    
    public void TakeDamage(float damage)
    {
        health -= damage;
        playerHealthBar.transform.localScale = new Vector3(
            health / 100f, 
            playerHealthBar.transform.localScale.y, 
            playerHealthBar.transform.localScale.z);
        if (health <= 0f)
        {
            Die();
            GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>().Die();
        }
        Debug.Log($"Player took {damage} damage, remaining health: {health}");
    }

    private void Die()
    {
        Destroy(gameObject);
        SceneManager.LoadScene("MainMenu");
    }


}
