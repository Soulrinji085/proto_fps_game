using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private GameObject weaponHolder;
    [SerializeField] private GameOverManager gameOverManager; // drag จาก Inspector

    private float health;
    private float lerpTimer;

    [Header("Health System")]
    public float maxHealth = 100;
    public float chipSpeed = 2f; //ความเร็วในการเคลื่อนของ HP bar เวลาโดนดาเมจ ใช้เวลาประมาณ 2 วินาทีในการตามให้ทัน
    public Image forntHP;// ภาพ HP bar ด้านหน้า
    public Image backHP;//  ภาพ HP bar ด้านหลัง

    [Header("Damage Overlay")]
    public Image damageOverlay;
    public float duration;
    public float fadeSpeed;

    private float durationTimer; // ตัวจับเวลา
    private bool isDead = false;

    void Start()
    {
        health = maxHealth;
        damageOverlay.color = new Color(damageOverlay.color.r, damageOverlay.color.g, damageOverlay.color.b, 0); //ซ่อน damage overlay
    }

    void Update()
    {
        health = Mathf.Clamp(health, 0, maxHealth);// จำกัด maxHealth ไม่ให้ติดลบ
        UpdateHealthUI(); // อัพเดท UI ของ HP bar

        if (health <= 0 && !isDead)
        {
            Die();
        }

        if (damageOverlay.color.a > 0)
        {
            if (health < 30) // ถ้าเลือดน้อยกว่า 30 จะทำให้เขิน
                return;

            durationTimer += Time.deltaTime; // เพิ่มตัวจับเวลา
            if (durationTimer > duration)
            {
                float temAlhpa = damageOverlay.color.a;// เก็บค่า alpha ปัจจุบัน
                temAlhpa -= Time.deltaTime * fadeSpeed; // ลดค่า alpha ตาม fadeSpeed
                damageOverlay.color = new Color(damageOverlay.color.r, damageOverlay.color.g, damageOverlay.color.b, temAlhpa); // อัพเดทค่า alpha ใหม่
            }
        }
    }

    public void UpdateHealthUI()
    {
        float fillF = forntHP.fillAmount;
        float fillB = backHP.fillAmount;
        float hFraction = health / maxHealth; //สัดส่วนพลังชีวิตที่เหลือ

        if (fillB > hFraction)
        {
            forntHP.fillAmount = hFraction; //frontHP จะลดทันทีตามเลือดจริงที่เหลือ
            backHP.color = Color.red;
            lerpTimer += Time.deltaTime; //เพิ่มเวลาที่ใช้ในการเคลื่อนของแถบเลือดด้านหลัง
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete; // ทำให้การลดช้าลงแบบ Smooth
            backHP.fillAmount = Mathf.Lerp(fillB, hFraction, percentComplete); // ลดแถบเลือดด้านหลังแบบ Smooth 
        }   // ใช้ Mathf.Lerp ค่อยๆ เลื่อนค่า backHP.fillAmount จากค่าเก่า (fillB) ไปหาค่าปัจจุบัน (hFraction)

        if (fillF < hFraction)
        {
            backHP.color = Color.green;
            backHP.fillAmount = hFraction;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            forntHP.fillAmount = Mathf.Lerp(fillF, backHP.fillAmount, percentComplete);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        lerpTimer = 0f;
        durationTimer = 0;
        damageOverlay.color = new Color(damageOverlay.color.r, damageOverlay.color.g, damageOverlay.color.b, 1); // แสดง damage overlay
    }

    public void RestoreHealth(float healAmount)
    {
        if (isDead) return;

        health += healAmount;
        lerpTimer = 0f;
    }

    private void Die()
    {
        isDead = true;

        if (weaponHolder != null)
            weaponHolder.SetActive(false);

        if (gameOverManager != null)
            gameOverManager.ShowGameOver();
    }
}
