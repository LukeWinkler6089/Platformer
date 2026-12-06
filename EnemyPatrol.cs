using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator animator;
    
    public Transform point1;
    public Transform point2;
    public float speed = 4;

    public bool takingDamage = false;
    public bool isDead = false;

    private Transform currentPoint;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        currentPoint = point2.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;
        if(!takingDamage)
        {
            if (currentPoint == point2) rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if(isDead) Destroy(gameObject);

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f)
        {
            if (currentPoint == point2) 
            {
                currentPoint = point1;
                sprite.flipX = true;
            }
            else 
            {
                currentPoint = point2;
                sprite.flipX = false;
            }
        }
        
    }
    
    public void GotHit()
    {
        animator.Play("Damaged");
    }
}
