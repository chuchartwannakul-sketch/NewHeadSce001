using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ImagePlate : MonoBehaviour, IInteractable
{
    public enum ActivationMode { PressToOpen, AutoOnEnter }

    [Header("Settings")]
    public ImageSequence sequence;
    public CutsceneManager cutsceneManager;
    public bool oneShot = true;
    public bool repeatable = false;
    public ActivationMode activationMode = ActivationMode.PressToOpen;
    bool used;

    public string Prompt => activationMode == ActivationMode.PressToOpen ? "Press [E] to View" : "";
    public bool CanInteract(Transform who) => !used || repeatable;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        // แสดง prompt ผ่าน Interactor อยู่แล้ว (ระยะ 2.5 ม.)

        if (activationMode == ActivationMode.AutoOnEnter)
        {
            TryPlay();
        }
        else
        {
            // ระบบ Interactor จะจัดการแสดง prompt ให้อยู่แล้ว
        }
    }

    public void Interact(Transform who)
    {
        if (activationMode == ActivationMode.PressToOpen)
        {
            TryPlay();
        }
    }

    void TryPlay()
    {
        if (oneShot && used && !repeatable) return;
        used = true;

        if (cutsceneManager && sequence)
            cutsceneManager.Play(sequence, null);
    }
}
