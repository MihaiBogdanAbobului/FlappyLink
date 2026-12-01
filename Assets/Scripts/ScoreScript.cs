using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;
    
    void Update()
    {
        scoreText.text = score.ToString();
    }

    public void Addpoint()
    {
        score += 1;
    }
}
