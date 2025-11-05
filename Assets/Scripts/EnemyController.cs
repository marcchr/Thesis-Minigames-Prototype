using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private GameObject bulletPrefab;
    private float horizontal;
    [SerializeField] private float maxHealth = 3;
    private float currentHealth = 3;
    private bool canShoot;
    [SerializeField] private float bulletOffset;
    private float cooldownTimer;
    [SerializeField] private float fireRate;
    Rigidbody2D rb2D;
    public EnemySpawner spawner;
    //CircleCollider2D circleCollider;
    //SpriteRenderer spriteRenderer;
    // bool isRespawning = false;
    // Start is called before the first frame update
    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        //circleCollider = GetComponent<CircleCollider2D>();
        //spriteRenderer = GetComponent<SpriteRenderer>();
        horizontal = 1f;
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentHealth <= 0) //&& isRespawning == false)
        {
            //gameObject.SetActive(false);
            //spawner.SpawnEnemy();
            spawner.canSpawn = true;
            Destroy(gameObject);
            //isRespawning = true;
            //circleCollider.enabled = false;
            //spriteRenderer.enabled = false;
            //Respawn();
        }

        if (canShoot)
        {
            Instantiate(bulletPrefab, transform); //new Vector3(gameObject.transform.position.x, gameObject.transform.position.y - bulletOffset), Quaternion.identity);
            canShoot = false;
            cooldownTimer = 0f;

        }

        if (!canShoot)
        {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= fireRate)
            {
                canShoot = true;
                cooldownTimer = 0f;
            }
        }
    }

    public void TakeDamage()
    {
        currentHealth--;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bounds"))
        {
            if(horizontal == 1f)
            {
                horizontal = -1f;
            }
            else
            {
                horizontal = 1f;
            }
        }
    }

    private void FixedUpdate()
    {
        rb2D.velocity = new Vector2(horizontal * movementSpeed, rb2D.velocity.y);
    }

    //private void Respawn()
    //{
    //    Debug.Log("respawn started");
    //    float elapsedTime = 0f;
    //    if (isRespawning == true)
    //    {
    //        elapsedTime += Time.deltaTime;
    //    }
    //    if (elapsedTime > 3f)
    //    {
    //        Debug.Log("setactive true");
    //        currentHealth = maxHealth;
    //        circleCollider.enabled = true;
    //        spriteRenderer.enabled = true;
    //        isRespawning = false;
    //    }
    //}
}
