using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private static int score = 0;

    void Start() => UpdateText();

    public static void AddScore(int value)
    {
        score += value;
        var sm = FindObjectOfType<ScoreManager>();
        if (sm != null) sm.UpdateText();
    }

    void UpdateText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}
