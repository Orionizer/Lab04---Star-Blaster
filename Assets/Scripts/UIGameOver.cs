using UnityEngine;
using TMPro;

public class UIGameOver : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;

    ScoreManager scoreManager;

    void Awake()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    void Start()
    {
        scoreText.text = "FINAL SCORE:\n" + scoreManager.GetScore();
    }
}
