using System;
using UnityEngine;

public class PlatformerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float knockbackForce = 3f;
    private float moveDir = 0;
    

    
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private bool onPlatform = false;
    private bool gettingKnockback = false;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public LayerMask platformLayer;

    private Animator animator;
    private SpriteRenderer sprite;


    private Vector3 spawnLocation;
    public GameObject sfxPlayer;
    private int coinCount = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(UnityEngine.Input.GetKey(UnityEngine.KeyCode.A)) 
        {
            moveDir = -1;
            
        }
        if(UnityEngine.Input.GetKey(UnityEngine.KeyCode.D)) 
        {
            moveDir = 1;
           
        }
        
        if 
        (
            (!UnityEngine.Input.GetKey(UnityEngine.KeyCode.A) && !UnityEngine.Input.GetKey(UnityEngine.KeyCode.D)) ||
            (UnityEngine.Input.GetKey(UnityEngine.KeyCode.A) && UnityEngine.Input.GetKey(UnityEngine.KeyCode.D))
            )moveDir = 0;
        
        if(!gettingKnockback)
        {
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        }
        
        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if(isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);
        
        
        if(UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if(transform.position.y < -7)
        {
            transform.position = spawnLocation;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if(onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
            coinCount = coinCount + 1;
            if (coinCount >= 30)
            {
                GameObject boss = GameObject.FindGameObjectWithTag("Boss");
                if (boss != null)
                {
                    Destroy(boss);
                }
                GameObject tmp = GameObject.FindGameObjectWithTag("TMP");
                {
                    Destroy(tmp);
                }
            }
        }
        if(collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            gettingKnockback = true;
            if(collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }
        }
        if(collision.gameObject.CompareTag("Boss"))
        {
            transform.position = spawnLocation;
        }
    }

}
