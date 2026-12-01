using UnityEngine;

public class Playerhealth : MonoBehaviour
{
    [SerializeField] private int playerHealth = 5;
    [SerializeField] private float invulnerableTime = 1f;
    private bool isInvulnerable;
    private int startingHealth;

    void Start()
    {
        startingHealth = playerHealth;
    }
    
    public void ResetHealth()
    {
        playerHealth = startingHealth;
    }
    public void ChangeHealth()
    {
        if (playerHealth <= 0)
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
        else if (!isInvulnerable)
        {
            playerHealth--;
            isInvulnerable = true;
            Invoke("CancelInvulnerability", invulnerableTime);
            Debug.Log(playerHealth);




        }


    }
    private void CancelInvulnerability()
    {
        isInvulnerable = false;
    }
}