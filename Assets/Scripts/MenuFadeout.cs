using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TitleSequence : MonoBehaviour
{
    [Header("UI Elements")]
    public CanvasGroup fadePanel;       // Black overlay
    public CanvasGroup klubText;
    public CanvasGroup apparitionText;
    public CanvasGroup zText;
    public CanvasGroup logoImage;
    public CanvasGroup textboxGroup;
    public CanvasGroup pressXImage;

    [Header("Timing")]
    public float blackFadeDuration = 2f;   // Fade-out duration of initial black screen
    public float fadeDuration = 1f;        // Each UI element fade-in duration
    public float delayBetween = 0.5f;      // Delay between each element
    public float fadeOutDuration = 1f;     // Fade-out duration when leaving title screen

    [Header("Scene")]
    public string mainMenuScene = "MainMenu";

    void Start()
    {
        StartCoroutine(PlayTitleSequence());
    }

    IEnumerator PlayTitleSequence()
    {
        // Step 1: Fade out black screen slowly
        yield return StartCoroutine(FadeCanvasGroup(fadePanel, 1, 0, blackFadeDuration));
        yield return new WaitForSeconds(delayBetween);

        // Step 2: Fade in text elements one by one
        yield return StartCoroutine(FadeCanvasGroup(klubText, 0, 1, fadeDuration));
        yield return new WaitForSeconds(delayBetween);

        yield return StartCoroutine(FadeCanvasGroup(apparitionText, 0, 1, fadeDuration));
        yield return new WaitForSeconds(delayBetween);

        yield return StartCoroutine(FadeCanvasGroup(zText, 0, 1, fadeDuration));
        yield return new WaitForSeconds(delayBetween);

        // Step 3: Fade in logo
        yield return StartCoroutine(FadeCanvasGroup(logoImage, 0, 1, fadeDuration));
        yield return new WaitForSeconds(delayBetween);

        // Step 4: Fade in textbox/buttons
        yield return StartCoroutine(FadeCanvasGroup(textboxGroup, 0, 1, fadeDuration));
        yield return new WaitForSeconds(delayBetween);

        // Step 5: Fade in Press X last
        yield return StartCoroutine(FadeCanvasGroup(pressXImage, 0, 1, fadeDuration));

        // Step 6: Wait for any key input to continue
        yield return StartCoroutine(WaitForInput());
    }

    IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end, float duration)
    {
        float time = 0;
        cg.alpha = start;

        while (time < duration)
        {
            cg.alpha = Mathf.Lerp(start, end, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        cg.alpha = end;
    }

    IEnumerator WaitForInput()
    {
        // Wait until the player presses any key
        while (!Input.anyKeyDown)
        {
            yield return null;
        }

        // Fade the black panel in to cover the screen
        yield return StartCoroutine(FadeCanvasGroup(fadePanel, 0, 1, fadeOutDuration));

        // Load Main Menu scene after fade
        SceneManager.LoadScene(mainMenuScene);
    }
}

