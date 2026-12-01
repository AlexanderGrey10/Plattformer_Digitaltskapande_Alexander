using UnityEngine;

public class PlayerAttackScript : MonoBehaviour
{
    Collider2D feet;
    Collider2D body;

    private ScoreManager ScoreManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        feet = GetComponent<CapsuleCollider2D>();
        body = GetComponent<BoxCollider2D>();

        ScoreManager = FindAnyObjectByType<ScoreManager>();
    }

    // Update is called once per frame
   

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (feet.IsTouchingLayers(LayerMask.GetMask("Enemy")) && collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);

            ScoreManager.AddScore();
            

        }
        else if (body.IsTouchingLayers(LayerMask.GetMask("Enemy")))
        {
            FindAnyObjectByType<Playerhealth>().ChangeHealth();
        }
    }   

}
