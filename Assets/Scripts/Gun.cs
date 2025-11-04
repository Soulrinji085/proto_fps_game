using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;

public class Gun : MonoBehaviour
{

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip shootSound;
    public AudioClip reloadSound;

    [Header("Gun stats")]
    public float damage = 10f;
    public float range = 100f;
    public float fireRate = 15f;
    public Camera fpsCam;
    public float impactForce = 30f;

    [Header("Text display")]
    public Gun gun;             
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI gunNameText;

    [Header("Ammo")]
    public int maxAmmo = 10;
    public int currentAmmo = -1 ;
    public int reserveAmmo = 30;
    public float reloadTime = 1f;
    
    private void Start()
    {
        currentAmmo = maxAmmo;
    }

    public Animator aniamtor;
    private bool isReloading = false;
    private void OnEnable() 
    {
        isReloading = false;
        aniamtor.SetBool("Reloading", false);
    }


    public ParticleSystem muzzleFlash;
    public GameObject impactEffect;
    private float nextTimeToFire = 0f; //ป้องกันการยิงรัวเกิน

    void Update()
    {
        
        if (isReloading)
            return;
        // r to reload
        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
        {
            StartCoroutine(Reload()); 
            return;
        }

        if (currentAmmo <= 0) //Reload อัตโนมัติ (ถ้ามีกระสุนสำรอง)
        {
            StartCoroutine(Reload());
            return;
        }
        
        // กระสุนในแม็กหมด auto reload 
        if (currentAmmo <= 0 && reserveAmmo > 0)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {                                           //กันยิงเร็วเกินไป
            if (currentAmmo > 0) // ยิงได้ถ้ามีกระสุน
            {
                nextTimeToFire = Time.time + 1f / fireRate;
                Shoot();
            }
            else
            {
                Debug.Log("No Ammo! Press R if you have reserve ammo.");
            }
        }

        //Update ammo display
        if (gun != null)
        {
            ammoText.text = gun.currentAmmo + " / " + gun.reserveAmmo;
            gunNameText.text = gun.gameObject.name;
        }
    }

    IEnumerator Reload()
    {
        if (reserveAmmo <= 0) // ถ้าไม่มีสำรอง → reload ไม่ได้
        {
            Debug.Log("Out of Ammo!"); //เขียนเตือน เพราะไม่ได้เสียง
            yield break;
        }

        audioSource.PlayOneShot(reloadSound);
        isReloading = true;
        aniamtor.SetBool("Reloading", true);

        yield return new WaitForSeconds(reloadTime); //รอเวลาตามค่าที่กำหนด หน่วงเวลาตอนเพื่อเติมกระสุน

        aniamtor.SetBool("Reloading", false);
        int neededAmmo = maxAmmo - currentAmmo;  // กระสุนที่ต้องเติมให้เต็มแม็ก
        int ammoToReload = Mathf.Min(neededAmmo, reserveAmmo); // เลือกเติมตามที่มี

        currentAmmo += ammoToReload;   // เติมกระสุนเข้าแม็ก
        reserveAmmo -= ammoToReload;   // หักออกจากสำรอง
        isReloading = false;
    }

    void Shoot()
    {
        audioSource.PlayOneShot(shootSound);
        muzzleFlash.Play();

        currentAmmo--;

        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range)) 
        {
            Debug.Log(hit.transform.name);

            // เช็คว่าที่โดนยิงมี tag เป็น Enemy หรือเปล่า
            if (hit.transform.CompareTag("Enemy"))
            {
                EnemyAI enemy = hit.transform.GetComponent<EnemyAI>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }

            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }

            GameObject ImpactGo = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(ImpactGo, 2f); //สร้าง impactEffect ตรงจุดกระทบ และทำลายทิ้งหลัง 2 วิ
        }
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount; //เวลาเก็บกระสุน (AmmoPickup) เรียก AddAmmo()
    }

}
