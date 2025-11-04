using UnityEngine;
using UnityEngine.UI;

public class target : MonoBehaviour
{
    //public Image hpBar;
    public float health = 50f;
    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
    void Update()
    {
        //UpdateUI();
    }

    //void UpdateUI()
    //{
    //    hpBar.fillAmount = health / 50f;
    //}
}
