using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float horizontal, vertical;
    private Vector3 direction;

    public float moveSpeed;
    public Rigidbody2D rb2D;
    public CircleCollider2D circleCollider;

    // Start is called before the first frame update
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        circleCollider = GetComponent<CircleCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
        direction = new Vector3 (horizontal, vertical, 0).normalized;
    }

    private void FixedUpdate()
    {
        rb2D.velocity = new Vector3(direction.x * moveSpeed, direction.y * moveSpeed);
    }
}
