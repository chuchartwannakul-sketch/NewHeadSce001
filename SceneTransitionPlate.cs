using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class SceneTransitionPlate : MonoBehaviour
{
    public string targetSceneName;
    public ImageSequence playOnArrive; // เล่นหลังโหลดเสร็จ
    public AudioClip stepSfx;

    bool loading;

    void OnTriggerEnter(Collider other)
    {
        if (loading) return;
        if (!other.CompareTag("Player")) return;
        loading = true;
        if (stepSfx) SoundManager.I?.PlaySfx(stepSfx);

        // Simple load scene
        SceneManager.LoadScene(targetSceneName);
        // Tip: สำหรับเล่นภาพทันทีหลังเข้า scene ให้วาง CutsceneManager ใน target scene
        // แล้วตั้ง Script ที่ Awake() เรียก Play(playOnArrive) หากพบค่าจาก GameObject "SceneEntryData" ฯลฯ
        // (เพื่อความสั้น: แนะนำวาง CutsceneManager ในแต่ละ scene และกำหนดให้มัน auto-play sequence ของ scene นั้น)
    }
}
