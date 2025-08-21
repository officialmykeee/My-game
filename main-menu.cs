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
    }

    public void PlayGame()
    {
        PlaySound();
        Debug.Log("Loading Game Scene...");
        SceneManager.LoadScene("GameScene"); // replace with your actual scene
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
}

/// <summary>
/// Handles hover/selection effects for gold buttons (▶ Play Game ◀ style).
/// </summary>
[RequireComponent(typeof(Button))]
public class GoldButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 originalScale;
    public Color normalGold = new Color(1f, 0.84f, 0f); // #FFD700
    public Color hoverGold = new Color(1f, 0.9f, 0.3f); // brighter gold
    public float hoverScale = 1.1f;

    private Text txt;
    private Outline outline;
    private string baseText;

    private void Start()
    {
        originalScale = transform.localScale;
        txt = GetComponentInChildren<Text>();
        outline = GetComponent<Outline>();

        if (txt != null)
        {
            baseText = txt.text; // save original label
            txt.color = normalGold;
        }

        if (outline != null)
            outline.effectColor = normalGold;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = originalScale * hoverScale;
        if (txt != null)
        {
            txt.color = hoverGold;
            txt.text = "▶ " + baseText + " ◀";
        }
        if (outline != null)
            outline.effectColor = hoverGold;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale;
        if (txt != null)
        {
            txt.color = normalGold;
            txt.text = baseText;
        }
        if (outline != null)
            outline.effectColor = normalGold;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = originalScale * 0.95f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = originalScale * hoverScale;
    }
}
