using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text ScoreText;

    private int score = 0;


    public void AddScore()
    {
        score++;
        ScoreText.SetText($"score: {score}");
    
    }
    


}
