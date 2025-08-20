using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;

    [Header("UI Controls")]
    public Slider volumeSlider;
    public Toggle fullscreenToggle;

    [Header("Audio")]
    public AudioSource buttonSound;

    [Header("Gold Button Settings")]
    public Color normalGold = new Color32(255, 215, 0, 200);  // soft gold
    public Color hoverGold = new Color32(255, 215, 0, 255);   // bright gold
    public float hoverScale = 1.1f;

    private void Start()
    {
        // Load saved settings
        float volume = PlayerPrefs.GetFloat("volume", 1f);
        bool fullscreen = PlayerPrefs.GetInt("fullscreen", 1) == 1;

        if (volumeSlider != null)
        {
            volumeSlider.value = volume;
            AudioListener.volume = volume;
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = fullscreen;
            Screen.fullScreen = fullscreen;
        }

        ShowPanel(mainMenuPanel);

        // Style all menu buttons gold at startup
        StyleButtons();
    }

    public void PlayGame()
    {
        PlaySound();
        Debug.Log("Loading Game Scene...");
        // Replace "GameScene" with your actual game scene name
        SceneManager.LoadScene("GameScene");
    }

    public void ExitGame()
    {
        PlaySound();
        Debug.Log("Exiting game...");
        Application.Quit();
    }

    public void ShowPanel(GameObject panel)
    {
        PlaySound();

        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);

        if (panel != null)
            panel.SetActive(true);
    }

    public void OnVolumeChange(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("volume", value);
    }

    public void OnFullscreenToggle(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("fullscreen", isFullscreen ? 1 : 0);
    }

    private void PlaySound()
    {
        if (buttonSound != null)
        {
            buttonSound.Stop();
            buttonSound.Play();
        }
    }

    // -------------------------
    // Gold Button Styling
    // -------------------------
    private void StyleButtons()
    {
        Button[] buttons = FindObjectsOfType<Button>();
        foreach (Button btn in buttons)
        {
            Text txt = btn.GetComponentInChildren<Text>();
            if (txt != null)
            {
                txt.color = normalGold; // gold text
                Outline outline = btn.gameObject.GetComponent<Outline>();
                if (outline == null) outline = btn.gameObject.AddComponent<Outline>();
                outline.effectColor = normalGold;
                outline.effectDistance = new Vector2(2, -2);
            }

            // Add hover handler if not already
            if (btn.gameObject.GetComponent<GoldButtonHover>() == null)
            {
                var hover = btn.gameObject.AddComponent<GoldButtonHover>();
                hover.normalGold = normalGold;
                hover.hoverGold = hoverGold;
                hover.hoverScale = hoverScale;
            }
        }
    }
}

// Handles hover scaling + glow
public class GoldButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 originalScale;
    public Color normalGold;
    public Color hoverGold;
    public float hoverScale = 1.1f;

    private Text txt;
    private Outline outline;

    private void Start()
    {
        originalScale = transform.localScale;
        txt = GetComponentInChildren<Text>();
        outline = GetComponent<Outline>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = originalScale * hoverScale;
        if (txt != null) txt.color = hoverGold;
        if (outline != null) outline.effectColor = hoverGold;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale;
        if (txt != null) txt.color = normalGold;
        if (outline != null) outline.effectColor = normalGold;
    }
}
