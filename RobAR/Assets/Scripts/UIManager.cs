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

    // Dummy internal money cache so legacy scripts still compile
    private int currentMoneyCache = 0;

    // ===== LEGACY COMPATIBILITY =====
    public int GetCurrentMoney()
    {
        return currentMoneyCache;
    }

    public void SetCurrentMoney(int value)
    {
        currentMoneyCache = value;
    }
    // =================================

    // Update objectives with money-based progress
    public void UpdateMoneyObjective(int goal, int current)
    {
        currentMoneyCache = current; // keep cache in sync
        progressText.text = $"Progreso: ${current:N0} / ${goal:N0}";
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
        yield return new WaitForSecondsRealtime(2f);

        Time.timeScale = 1f;

        if (introTipManager != null)
        {
            introTipManager.ShowTipAndLoadScene(
                "Pasaste al nivel 2, ahora podes usar la G cuando estes en un aprieto para lanzar una granada de humo!",
                "Scene 2"
            );
        }
        else
        {
            if (screenFader != null)
                screenFader.FadeToScene("Scene 2");
            else
                SceneManager.LoadScene("Scene 2");
        }
    }

    public void OnRetryClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
