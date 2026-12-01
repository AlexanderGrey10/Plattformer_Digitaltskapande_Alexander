using UnityEngine;

public class DetectPlayer : MonoBehaviour
{
    [SerializeField] float circleRadius = 0.5f;
    [SerializeField] float castDistance = 5f;
    [SerializeField] LayerMask detectionlayer;

    Collider2D spike;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private void Start()
    {
        spike = GetComponent<PolygonCollider2D>();
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        CheckBelow();   
    }

    void CheckBelow()
    {
        RaycastHit2D hit = Physics2D.CircleCast(transform.position, circleRadius, Vector2.down, castDistance, detectionlayer);
            if (hit == true)
        {
            Fall();
        }
    }

    private void Fall()
    {
        rb.WakeUp();
        spriteRenderer.color = Color.red;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ( spike.IsTouchingLayers(LayerMask.GetMask("Player")) && collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<Playerhealth>().ChangeHealth();
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, circleRadius);
        Gizmos.DrawWireSphere(transform.position + Vector3.down * castDistance, circleRadius);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * castDistance);
    
    }
}

