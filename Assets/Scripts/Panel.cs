using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Panel : MonoBehaviour
{
    [SerializeField] private Button menuButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text text;
    [SerializeField] private string menuSceneName = "MainMenu";

    private GallowsUI ui;

    private void Start()
    {
        if (menuButton != null)
            menuButton.onClick.AddListener(OnMenuButton);
        else
            Debug.LogWarning("Panel: menuButton not assigned.");

        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueButton);
        else
            Debug.LogWarning("Panel: continueButton not assigned.");

        if (text == null)
            Debug.LogWarning("Panel: feedback text (TMP_Text) not assigned.");

        ui = FindObjectOfType<GallowsUI>();
        if (ui == null)
            Debug.LogWarning("Panel: GallowsUI not found in scene. Continue will not work.");
    }

    private void OnMenuButton()
    {
        if (string.IsNullOrEmpty(menuSceneName))
        {
            Debug.LogWarning("Panel: menuSceneName is empty. Assign scene name in inspector.");
            return;
        }
        SceneManager.LoadScene(menuSceneName);
    }

    private void OnContinueButton()
    {
        if (ui != null)
        {
            ui.OnContinueButton();
        }
        else
        {
            Debug.LogWarning("Panel: Cannot continue — GallowsUI not found.");
        }
    }

    public void SetFeedback(int lives)
    {
        if (text == null) return;

        string msg = lives switch
        {
            6 => "You're a genius!",
            5 => "Excellent!",
            4 => "Great!",
            3 => "Good job.",
            2 => "Keep practicing.",
            1 => "Tough luck.",
            0 => "Better luck next time.",
            _ => "Nice play."
        };

        text.text = msg;
    }
}