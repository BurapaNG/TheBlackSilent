using UnityEngine;
using UnityEngine.SceneManagement; // *สำคัญมาก* ต้องมีเพื่อโหลดฉากใหม่

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverUI; // ลาก Panel Game Over มาใส่ตรงนี้

    // ฟังก์ชันนี้จะถูกเรียกเมื่อผู้เล่นตาย
    public void TriggerGameOver()
    {
        gameOverUI.SetActive(true); // เปิดหน้าต่าง Game Over
        Time.timeScale = 0f; // หยุดเวลาในเกม (ศัตรูจะหยุดเดิน)

        // ถ้าเป็นเกม FPS ที่ซ่อนเมาส์ไว้ ต้องปลดล็อคเมาส์ด้วย ไม่งั้นกดปุ่มไม่ได้
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ฟังก์ชันสำหรับปุ่ม "เล่นใหม่"
    public void RestartGame()
    {
        // คืนค่าเวลาให้เดินปกติ (สำคัญมาก! ถ้าลืม เกมรอบหน้าจะค้าง)
        Time.timeScale = 1f;

        // โหลดฉากปัจจุบันใหม่
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ฟังก์ชันสำหรับปุ่ม "ออกเกม"
    public void QuitGame()
    {
        Debug.Log("ออกจากเกมแล้ว (ใช้ได้จริงตอน Build เกม)");
        Application.Quit();
    }
}