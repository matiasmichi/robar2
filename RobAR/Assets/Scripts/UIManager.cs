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
    public IntroTipManager introTipManager;

    // === Update objectives with money-based progress ===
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
        levelCompleteText.gameObject.SetActive(true);
        StartCoroutine(AdvanceToNextLevel());
    }

    private IEnumerator AdvanceToNextLevel()
    {
        yield return new WaitForSecondsRealtime(2f); // Wait 2 seconds while paused

        // Now resume time and handle scene transition
        Time.timeScale = 1f;

        // Use IntroTipManager for the tip/fade
        if (introTipManager != null)
        {
            introTipManager.ShowTipAndLoadScene(
                "Pasaste al nivel 2, ahora podes usar la G cuando estes en un aprieto para lanzar una granada de humo!",
                "Scene 2"
            );
        }
        else
        {
            // fallback in case IntroTipManager is missing
            if (screenFader != null)
                screenFader.FadeToScene("Scene 2");
            else
                SceneManager.LoadScene("Scene 2");
        }
    }

    public void OnRetryClicked()
    {
        Debug.Log("Retry button clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}