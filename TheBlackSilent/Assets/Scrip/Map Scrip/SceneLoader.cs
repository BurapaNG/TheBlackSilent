using UnityEngine;
using UnityEngine.SceneManagement; // ต้องเพิ่มบรรทัดนี้เพื่อใช้งานการโหลดฉาก

public class SceneLoader : MonoBehaviour
{
    // ฟังก์ชันนี้จะถูกเรียกใช้เมื่อผู้เล่นกดปุ่ม
    // เราใช้ public เพื่อให้ Inspector ของปุ่มมองเห็นฟังก์ชันนี้
    public void LoadTargetScene(string sceneName)
    {
        // ตรวจสอบว่าชื่อฉากไม่ว่างเปล่าก่อนทำการโหลด
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Scene name cannot be empty!");
            return;
        }

        // ใช้ SceneManager.LoadScene เพื่อโหลดฉากตามชื่อที่ระบุ
        SceneManager.LoadScene(sceneName);
    }
}