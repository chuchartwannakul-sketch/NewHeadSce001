using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CutsceneTrigger : MonoBehaviour
{
    [Header("Cutscene Data")]
    public ImageTextSequence sequence;

    [Header("UI References")]
    public GameObject canvasGroup;   // Canvas หลัก
    public Image displayImage;       // ช่องโชว์ภาพ
    public TMP_Text displayText;     // ช่องโชว์ข้อความ

    [Header("Options")]
    [Tooltip("ถ้าเปิดไว้จะสามารถเล่นได้หลายครั้ง ถ้าปิดจะเล่นได้แค่ครั้งเดียว")]
    public bool canReplay = true;

    private int index = -1;
    private bool isActive = false;
    private bool hasPlayed = false;

    void Start()
    {
        if (canvasGroup != null)
            canvasGroup.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        // ตรวจสอบว่าเป็นผู้เล่นและยังไม่กำลังเล่น
        if (other.CompareTag("Player") && !isActive)
        {
            // ถ้าเล่นได้แค่ครั้งเดียวและเคยเล่นไปแล้ว ให้ข้าม
            if (!canReplay && hasPlayed)
                return;

            StartCutscene();
        }
    }

    void Update()
    {
        if (isActive && Input.GetMouseButtonDown(0))
        {
            NextSlide();
        }
    }

    void StartCutscene()
    {
        if (sequence == null || sequence.images.Length == 0) return;

        isActive = true;
        hasPlayed = true; // บันทึกว่าเล่นแล้ว
        index = -1;
        canvasGroup.SetActive(true);
        NextSlide();
    }

    void NextSlide()
    {
        index++;

        if (index < sequence.images.Length)
        {
            displayImage.sprite = sequence.images[index];

            if (index < sequence.texts.Length)
                displayText.text = sequence.texts[index];
            else
                displayText.text = "";
        }
        else
        {
            EndCutscene();
        }
    }

    void EndCutscene()
    {
        isActive = false;
        canvasGroup.SetActive(false);
    }
}
