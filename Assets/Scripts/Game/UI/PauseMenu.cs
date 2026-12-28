using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(GameFlow))]
public class PauseMenu : MonoBehaviour
{
    private const int SortingOrder = 160;

    private GameFlow flow;
    private GameObject view;
    private TMP_Text restartLabel;
    private TMP_Text soundLabel;
    private bool confirmRestart;

    private void Awake()
    {
        flow = GetComponent<GameFlow>();
        Build();
        flow.PauseChanged += OnPauseChanged;
    }

    private void OnDestroy()
    {
        flow.PauseChanged -= OnPauseChanged;
    }

    private void Build()
    {
        view = UiKit.Canvas("PauseCanvas", transform, SortingOrder).gameObject;
        UiKit.Fill(view.transform, UiKit.Scrim);

        Transform panel = UiKit.Frame(view.transform, Vector2.zero, new Vector2(520f, 600f)).transform;
        UiKit.Label(panel, "PAUSED", 56f, UiKit.Accent, new Vector2(0f, 230f), new Vector2(480f, 80f));

        Row(panel, 0, "Resume", flow.Resume);
        restartLabel = Row(panel, 1, "Restart", RequestRestart);
        soundLabel = Row(panel, 2, string.Empty, ToggleSound);
        Row(panel, 3, "Main Menu", MainMenu.ReturnToMenu);

        view.SetActive(false);
    }

    private TMP_Text Row(Transform panel, int index, string text, UnityAction onClick)
    {
        Image image = UiKit.Box(panel, UiKit.Border, new Vector2(0f, 110f - index * 110f), new Vector2(400f, 90f));
        UiKit.Button(image, onClick);
        return UiKit.Label(image.transform, text, 34f, UiKit.Text, Vector2.zero, new Vector2(400f, 90f));
    }

    private void OnPauseChanged(bool paused)
    {
        confirmRestart = false;
        restartLabel.text = "Restart";
        RefreshSoundLabel();
        view.SetActive(paused && !flow.GameOver);
    }

    private void RequestRestart()
    {
        if (confirmRestart)
        {
            flow.Restart();
            return;
        }

        confirmRestart = true;
        restartLabel.text = PointerInput.IsTouch ? "Tap again" : "Click again";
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
