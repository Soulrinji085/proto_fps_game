using UnityEngine;
using UnityEngine.AI;
using System; // ใช้สำหรับ Action (Event)
using UnityEngine.UI;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float maxHealth = 25f;
    private float health;
    public Image HPbar;

    [Header("AI Settings")]
    public NavMeshAgent agent;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public int damage = 10;

    [Header("Movement Settings")]
    public float defaultSpeed = 3.5f;

    [Header("Drop Settings")]
    public GameObject ammoPrefab;  
    public GameObject healPrefab;   
    [Range(0f, 1f)] public float dropChance = 0.7f; // โอกาสที่จะดรอป 

    private Transform player;
    private float lastAttackTime = 0f;

    private Renderer rend;
    private Color originalColor;
    public Color hitColor = Color.red;
    public float flashTime = 0.2f;

    public event Action OnDeath;

    void Start()
    {
        health = maxHealth;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        rend = GetComponentInChildren<Renderer>();
        if (rend != null) originalColor = rend.material.color;

        if (agent != null && agent.speed <= 0f) agent.speed = defaultSpeed;
    }

    void Update()
    {
        UpdateUI();
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            AttackPlayer();
        }

    }

    void AttackPlayer()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            Debug.Log("Enemy attacks player for " + damage + " damage!");
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);

            lastAttackTime = Time.time;
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;

        if (rend != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlashRed());
        }

        if (health <= 0f) Die();
    }

    System.Collections.IEnumerator FlashRed()
    {
        rend.material.color = hitColor;
        yield return new WaitForSeconds(flashTime);
        rend.material.color = originalColor;
    }

    void Die()
    {
        // Event
        OnDeath?.Invoke();

        // สุ่ม Drop
        TryDropItem();

        Destroy(gameObject);
    }

    void TryDropItem()
    {
        float rand = UnityEngine.Random.value; // ได้ค่าระหว่าง 0 - 1

        if (rand <= dropChance)
        {
            // เลือกว่าจะ Drop อะไร (50/50)
            if (UnityEngine.Random.value < 0.5f)
            {
                Instantiate(ammoPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                Instantiate(healPrefab, transform.position, Quaternion.identity);
            }
        }
    }
    void UpdateUI()
    {
        HPbar.fillAmount = Mathf.Clamp01(health / maxHealth);
    }
}
