using UnityEngine;

public class CarEnd : Interactable
{

    public Animator aniamtor;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject WaveSpawner;
    [SerializeField] private GameObject PlayerUI;
    [SerializeField] private GameObject Camera2; // Drag WeaponHolder จาก Player มาใส่

    protected override void Interact()
    {
        wap();
    }

    void wap()
    {
        aniamtor.SetBool("Drive", true);
        Player.gameObject.SetActive(false);
        PlayerUI.gameObject.SetActive(false);
        WaveSpawner.gameObject.SetActive(false);
        Camera2.gameObject.SetActive(true);

        Invoke(nameof(backToMenu), 15f);
    }
    void backToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
}
