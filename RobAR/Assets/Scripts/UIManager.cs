using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI gameOverText;

    public void UpdateObjective(int goal, int current)
    {
        objectiveText.text = $"Objective: Steal from {goal} people";
        progressText.text = $"Progress: {current}/{goal}";
    }

    public void ShowGameOver()
    {
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = "ARRESTED! GAME OVER";
        Time.timeScale = 0f;
    }

    public void ShowLevelComplete()
    {
        gameOverText.gameObject.SetActive(true);
        gameOverText.text = "LEVEL COMPLETE!";
        Time.timeScale = 0f;
    }
}
