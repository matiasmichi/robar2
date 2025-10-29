using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class IntroTipManager : MonoBehaviour
{
    [Header("UI References")]
    public CanvasGroup fadePanel; // black panel covering the screen
    public TextMeshProUGUI tipText;
    public float fadeDuration = 1f; // fade speed
    public float tipDisplayTime = 3f; // how long the tip shows

    private void Awake()
    {
        if (fadePanel != null)
        {
            fadePanel.alpha = 0f; // start transparent
            fadePanel.gameObject.SetActive(true);
        }

        if (tipText != null)
            tipText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Call this to show a tip and load a new scene.
    /// </summary>
    public void ShowTipAndLoadScene(string tip, string sceneName)
    {
        StartCoroutine(TipRoutine(tip, sceneName));
    }

    private IEnumerator TipRoutine(string tip, string sceneName)
    {
        // Pause gameplay
        Time.timeScale = 0f;

        // Activate panel and text
        fadePanel.gameObject.SetActive(true);
        fadePanel.alpha = 0f;
        tipText.text = tip;
        tipText.gameObject.SetActive(true);

        // Fade in
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadePanel.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }
        fadePanel.alpha = 1f;

        // Wait while tip is visible
        yield return new WaitForSecondsRealtime(tipDisplayTime);

        // Resume time *just before* changing scenes
        Time.timeScale = 1f;

        // Hide tip text (panel stays black)
        tipText.gameObject.SetActive(false);

        // Load the next scene while black panel is still visible
        SceneManager.LoadScene(sceneName);
    }
}
