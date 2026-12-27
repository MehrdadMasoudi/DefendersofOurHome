using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private static bool skipOnLoad;

    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject helpPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button helpButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button gameOverMenuButton;
    [SerializeField] private TMP_Text soundLabel;

    private GameFlow flow;

    public static bool IsOpen { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        skipOnLoad = false;
        IsOpen = false;
    }

    public void Initialize(GameFlow gameFlow)
    {
        flow = gameFlow;
        flow.GameOverRaised += ShowGameOverButton;

        playButton.onClick.AddListener(Play);
        helpButton.onClick.AddListener(() => ShowHelp(true));
        backButton.onClick.AddListener(() => ShowHelp(false));
        soundButton.onClick.AddListener(ToggleSound);
        quitButton.onClick.AddListener(Application.Quit);
        gameOverMenuButton.onClick.AddListener(ReturnToMenu);

        IsOpen = !skipOnLoad;
        menuPanel.SetActive(IsOpen);
        helpPanel.SetActive(false);
        gameOverMenuButton.gameObject.SetActive(false);
        RefreshSoundLabel();

        if (!IsOpen) return;

        GuiInput.ModalOwner = this;
        Time.timeScale = 0f;
    }

    private void OnDestroy()
    {
        if (flow != null) flow.GameOverRaised -= ShowGameOverButton;
        if (ReferenceEquals(GuiInput.ModalOwner, this)) GuiInput.ModalOwner = null;
        IsOpen = false;
    }

    public static void ReturnToMenu()
    {
        skipOnLoad = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Play()
    {
        skipOnLoad = true;
        IsOpen = false;
        menuPanel.SetActive(false);
        GuiInput.ModalOwner = null;
        Time.timeScale = GameSpeed.Multiplier;
    }

    private void ShowHelp(bool visible)
    {
        helpPanel.SetActive(visible);
        menuPanel.SetActive(!visible);
    }

    private void ShowGameOverButton()
    {
        gameOverMenuButton.gameObject.SetActive(true);
    }

    private void ToggleSound()
    {
        AudioListener.volume = AudioListener.volume > 0f ? 0f : 1f;
        RefreshSoundLabel();
    }

    private void RefreshSoundLabel()
    {
        soundLabel.text = AudioListener.volume > 0f ? "Sound: On" : "Sound: Off";
    }
}
