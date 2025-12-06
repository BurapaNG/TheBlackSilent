using UnityEngine;
using UnityEngine.UI;

// ผมคง Inherit PlayerController ไว้ให้ ตัวละครจะได้เดินได้เหมือนเดิมครับ
public class PlayerHealth : PlayerController
{
    [Header("Player Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Screen Effects")]
    public Image damageOverlay; // ช่องนี้จะโผล่มาแล้วหลังจากแก้ Error เสร็จ
    public float flashSpeed = 5f; // ปรับให้เร็วขึ้นหน่อย (จาก 0.5 เป็น 5) จะได้เห็นผลชัด
    public Color flashColor = new Color(1f, 0f, 0f, 0.5f);

    [Header("Game Over")]
    public GameOverManager gameOverManager;

    // ลบ private Animator animator; ออก เพราะใน PlayerController น่าจะมีอยู่แล้ว
    // แต่ถ้าใน PlayerController ไม่มี ให้ใส่กลับเข้ามาได้ครับ

    private bool damaged = false;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        // animator = GetComponent<Animator>(); // เปิดใช้ถ้าจำเป็น
    }

    void Update()
    {
        // เรียกใช้ฟังก์ชันจัดการหน้าจอแดงตลอดเวลา
        UpdateDamageScreen();
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        damaged = true;
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateDamageScreen() // แก้คำผิดจาก Sreen เป็น Screen
    {
        if (damageOverlay == null) return; // ถ้าลืมใส่รูป ไม่ต้องทำต่อ กัน Error

        // 1. คำนวณความแดงตามเลือด (ยิ่งเลือดน้อย ยิ่งแดง)
        float healthPercent = (float)currentHealth / maxHealth;
        float targetAlpha = 1f - healthPercent;

        // จำกัดความแดงไม่ให้เกิน 0.8 (เดี๋ยวจะมองไม่เห็นทาง)
        targetAlpha = Mathf.Clamp(targetAlpha, 0f, 0.8f);

        Color currentColor = damageOverlay.color;

        if (damaged)
        {
            // 2. ถ้าเพิ่งโดนตี ให้แวบเป็นสีแดงทันที (Flash)
            damageOverlay.color = flashColor;
            damaged = false; // รีเซ็ตสถานะทันที
        }
        else
        {
            // 3. ถ้าปกติ ให้ค่อยๆ เปลี่ยนความเข้มตามเลือดที่เหลือ
            currentColor.a = Mathf.Lerp(currentColor.a, targetAlpha, flashSpeed * Time.deltaTime);
            damageOverlay.color = currentColor;
        }
    }

    void Die()
    {
        isDead = true;
        currentHealth = 0;
        Debug.Log("Player Died");

        // ปิดการเคลื่อนไหว (เพราะเราสืบทอดมาจาก PlayerController)
        this.enabled = false;

        if (gameOverManager != null)
        {
            gameOverManager.TriggerGameOver();
        }
        else
        {
            Debug.LogError("อย่าลืมลาก GameOverManager มาใส่ใน Inspector นะครับ!");
        }
    }
}