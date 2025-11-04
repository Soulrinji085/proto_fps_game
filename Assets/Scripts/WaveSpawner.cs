using System.Collections;
using UnityEngine;
using TMPro;

public class WaveSpawner : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI waveCountText;
    public TextMeshProUGUI countdownText;

    [Header("Enemy Settings")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    [Header("Wave Settings")]
    public int startEnemyCount = 3;
    public float spawnRate = 1.0f;
    public float spawnRateDecrease = 0.1f; // ความเร็ว spawn เพิ่มขึ้นต่อ wave
    public int enemyIncreasePerWave = 3;
    public int maxWave = 5;

    [Header("Enemy Speed Settings")]
    public float baseEnemySpeed = 3.5f;       // ความเร็วเริ่มต้นของศัตรู
    public float speedIncreasePerWave = 0.5f; // ความเร็วที่เพิ่มขึ้นต่อ wave

    [Header("Escape Door Settings")]
    public Animator escOpen;

    [Header("Win Settings")]
    public TextMeshProUGUI winText;

    private int waveCount = 1;
    private int aliveEnemies = 0; //ตัวเก็บนับจำนวนศัตรูที่ยังมีชีวิตอยู่ในฉาก
    private bool spawning = false;

    void Start()
    {
        if (winText != null)
        {
            winText.gameObject.SetActive(false); // ซ่อนข้อความชนะไว้ก่อน
        }
    }

    void Update()
    {
        waveCountText.text = "ศึกที่: " + waveCount.ToString();

        if (aliveEnemies == 0 && !spawning && waveCount <= maxWave)
        {
            if (waveCount == maxWave)
            {
                StartCoroutine(SpawnWave());
            }
            else
            {
                StartCoroutine(NextWaveCountdown(10)); //ถ้าไม่ใช่ Wave สุดท้าย → รอ 10 วินาที
            }
        }
    }

    IEnumerator NextWaveCountdown(int countdownTime)
    {
        spawning = true; // ป้องกันไม่ให้เริ่มนับถอยหลังซ้ำ

        for (int i = countdownTime; i > 0; i--)
        {
            countdownText.text = "บางอย่างกำลังคืบคลานในอีก: " + i;
            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "";// เคลียร์ข้อความนับถอยหลัง
        yield return StartCoroutine(SpawnWave()); // เริ่ม Spawn Wave หลังนับถอยหลังเสร็จ
    }

    IEnumerator SpawnWave()
    {
        spawning = true;

        int enemyCount = startEnemyCount + (waveCount - 1) * enemyIncreasePerWave;

        for (int i = 0; i < enemyCount; i++)
        {
            //สุ่มตำแหน่ง spawn
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
            enemyAI.OnDeath += EnemyDied;

            // ปรับความเร็วศัตรูตาม Wave
            enemyAI.agent.speed = baseEnemySpeed + (waveCount - 1) * speedIncreasePerWave;

            aliveEnemies++; // เพิ่มจำนวนศัตรูที่มีชีวิตอยู่

            yield return new WaitForSeconds(spawnRate); //
        }

        spawnRate = Mathf.Max(0.1f, spawnRate - spawnRateDecrease); // ปรับ spawn rate ให้เร็วขึ้น แต่ไม่ต่ำกว่า 0.1
        waveCount++; // เพิ่ม Wave ถัดไป
        spawning = false;
    }

    void EnemyDied()
    {
        aliveEnemies--; // ลดจำนวนศัตรูที่มีชีวิตอยู่เมื่อศัตรูตาย

        // ถ้าศัตรูหมดและครบทุก Wave → ชนะเกม
        if (aliveEnemies <= 0 && waveCount > maxWave)
        {
            if (escOpen != null)
            {
                escOpen.SetBool("EscOpen", true);
            }

            if (winText != null)
            {
                winText.gameObject.SetActive(true);
                winText.text = "จงหาทางออก";
            }
        }
    }
}
