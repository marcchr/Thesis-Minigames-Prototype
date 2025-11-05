using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ShipController : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private Rigidbody2D rb2D;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletOffset;
    [SerializeField] private float fireRate;
    private float cooldownTimer = 0f;
    private bool canShoot;
    private float horizontal;
    [SerializeField] private float maxHealth = 5;
    [SerializeField] Image healthBarFill;
    private float currentHealth = 5;

    [SerializeField] QuizManager quizManager;

    // Start is called before the first frame update
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        //horizontal = Input.GetAxisRaw("Horizontal");
        if (Input.GetKey(KeyCode.A))
        {
            if (quizManager.activeBugs[0] == false)
            {
                horizontal = -1f;
            }
            else
            {
                horizontal = 1f;
            }

            if (quizManager.activeBugs[2] == true)
            {
                transform.Rotate(new Vector3(0, 0, 3));
            }
        }
        else if (Input.GetKey(KeyCode.D))
        {
            if (quizManager.activeBugs[0] == false)
            {
                horizontal = 1f;
            }
            else
            {
                horizontal = -1f;
            }

            if (quizManager.activeBugs[2] == true)
            {
                transform.Rotate(new Vector3(0, 0, -3));
            }
        }
        else
        {
            horizontal = 0f;
        }

        if (Input.GetKey(KeyCode.Space) && canShoot)
        {
            if (quizManager.activeBugs[1] == false)
            {
                Instantiate(bulletPrefab, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + bulletOffset), Quaternion.identity);
            }
            else
            {
                Instantiate(bulletPrefab, new Vector3(gameObject.transform.position.x + 3, gameObject.transform.position.y + bulletOffset), Quaternion.identity);
            }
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

        if (currentHealth < 0f)
        {
            gameObject.SetActive(false);
            //respawn ship
        }

    }

    private void FixedUpdate()
    {
        rb2D.velocity = new Vector2(horizontal * movementSpeed, rb2D.velocity.y);
    }

    public void TakeDamage()
    {
        if (quizManager.activeBugs[3] == false)
        {
            currentHealth--;
        }
        healthBarFill.fillAmount = currentHealth / maxHealth;
    }
}
