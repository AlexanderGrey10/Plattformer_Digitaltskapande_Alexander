using UnityEngine;

public class Lava : MonoBehaviour
{
    [SerializeField] LayerMask detectionlayer;

    Collider2D Magma;
    void Start()
    {
        Magma = GetComponent<BoxCollider2D>();
    }
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (Magma.IsTouchingLayers(LayerMask.GetMask("Player")) && collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<Playerhealth>().ChangeHealth();
        }
    }
}
