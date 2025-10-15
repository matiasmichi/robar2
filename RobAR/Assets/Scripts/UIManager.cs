using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI levelCompleteText;
    public GameObject gameOverPanel;
    public Button retryButton;
    public ScreenFader screenFader;


    // === New version uses money-based progress with commas ===
    public void UpdateMoneyObjective(int goal, int current)
    {
        objectiveText.text = $"Objetivo: Robar ${goal.ToString("N0")}";
        progressText.text = $"Progreso: ${current.ToString("N0")} / ${goal.ToString("N0")}";
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowLevelComplete()
    {
        Time.timeScale = 0f;
        StartCoroutine(AdvanceToNextLevel());
        levelCompleteText.gameObject.SetActive(true);

    }

    private IEnumerator AdvanceToNextLevel()
    {
        yield return new WaitForSecondsRealtime(1f);
        Time.timeScale = 1f;
        if (screenFader != null)
        {
            screenFader.FadeToScene("Scene 2");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scene 2");
        }
    }


    public void OnRetryClicked()
    {
        Debug.Log("Retry button clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
