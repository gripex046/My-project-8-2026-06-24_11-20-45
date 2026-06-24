using TMPro;
using UnityEngine;

public class GallowsUI : MonoBehaviour
{
    public TMP_Text wordText;
    public TMP_Text hintText;
    public TMP_Text livesText;
    public TMP_Text timerText;

    public GameObject endMenu;

    [HideInInspector] public bool continueRequested;
    [HideInInspector] public bool exitRequested;

    private void Start()
    {
        if (hintText != null)
            hintText.gameObject.SetActive(false);
        if (timerText != null)
            timerText.gameObject.SetActive(false);
        if (endMenu != null)
            endMenu.SetActive(false);
    }

    public void ShowWord(string masked)
    {
        if (wordText == null)
        {
            Debug.LogWarning("GallowsUI: wordText not assigned in inspector.");
            return;
        }
        wordText.text = masked;
    }

    public void SetLives(int lives)
    {
        if (livesText == null)
        {
            Debug.LogWarning("GallowsUI: livesText not assigned in inspector.");
            return;
        }
        livesText.text = $"Lives: {lives}";
    }

    public void ShowHint(string hint)
    {
        if (hintText == null)
        {
            Debug.LogWarning("GallowsUI: hintText not assigned in inspector.");
            return;
        }
        hintText.text = hint;
        hintText.gameObject.SetActive(true);
    }
    public void HideHint()
    {
        if (hintText == null) return;
        hintText.gameObject.SetActive(false);
    }

    public void SetTimer(float seconds)
    {
        if (timerText == null)
        {
            Debug.LogWarning("GallowsUI: timerText not assigned in inspector.");
            return;
        }
        timerText.gameObject.SetActive(true);
        var ts = System.TimeSpan.FromSeconds(Mathf.Max(0, seconds));
        timerText.text = $"Time: {ts.Minutes:D2}:{ts.Seconds:D2}";
    }

    public void HideTimer()
    {
        if (timerText == null) return;
        timerText.gameObject.SetActive(false);
    }

    public void ShowEndMenu()
    {
        if (endMenu == null)
        {
            Debug.LogWarning("GallowsUI: endMenu not assigned in inspector.");
            return;
        }
        continueRequested = false;
        exitRequested = false;
        endMenu.SetActive(true);
    }

    public void HideEndMenu()
    {
        if (endMenu == null) return;
        endMenu.SetActive(false);
    }

    public void OnContinueButton() => continueRequested = true;
    public void OnExitButton() => exitRequested = true;
}