using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CutsceneManager : MonoBehaviour
{
    public CanvasGroup group;
    public Image display;
    public TMP_Text caption;
    public ImageSequence sequence;

    int index = -1;
    System.Action onFinished;

    void Awake() { Hide(); }

    public void Play(ImageSequence seq, System.Action finished = null)
    {
        sequence = seq; onFinished = finished; index = -1;
        if (seq && seq.openSfx) SoundManager.I?.PlaySfx(seq.openSfx);
        if (seq && seq.bgm) SoundManager.I?.PlayBgm(seq.bgm, 0.8f);
        Show(); Next();
        LockGame(true);
    }

    public void OnClickNext()
    {
        Next();
    }

    void Next()
    {
        index++;
        if (sequence == null || sequence.images == null || index >= sequence.images.Length)
        {
            if (sequence && sequence.closeSfx) SoundManager.I?.PlaySfx(sequence.closeSfx);
            Hide(); LockGame(false); onFinished?.Invoke(); return;
        }
        if (display) display.sprite = sequence.images[index];
        if (caption)
        {
            string text = (sequence.captions != null && index < sequence.captions.Length) ? sequence.captions[index] : "";
            caption.text = text;
        }
        if (sequence && sequence.nextSfx) SoundManager.I?.PlaySfx(sequence.nextSfx);
    }

    void Show() { if (group) { group.alpha = 1; group.blocksRaycasts = true; group.interactable = true; } }
    void Hide() { if (group) { group.alpha = 0; group.blocksRaycasts = false; group.interactable = false; } }

    void LockGame(bool locked)
    {
        Time.timeScale = locked ? 0f : 1f;
        Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = locked;
    }
}
