using UnityEngine;

public class MonsterAI : MonoBehaviour
{
    [Header("Hedef")]
    public Transform player;
    private PlayerMovement playerMovement;
    private Rigidbody playerRb;

    [Header("Hareket Ayarlari")]
    public float takipHizi = 3f;
    public float algiMesafesi = 60f;
    public float saldiriMesafesi = 5f;
    public float donusHizi = 2f;

    [Header("Saldiri Ayarlari")]
    public float saldiriHasari = 20f;
    public float saldiriBekleme = 2f;
    public float geriFirlatmaGucu = 12f;

    [Header("Su Seviyesi")]
    public float suSeviyesi = -1f;

    private float sonSaldiriZamani = 0f;

    void Start()
    {
        playerMovement = player.GetComponent<PlayerMovement>();
        playerRb = player.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (player == null) return;
        if (playerMovement.currentStamina <= 0) return;

        // Y sabit tut (gomulmesin)
        Vector3 sabitPoz = transform.position;
        sabitPoz.y = suSeviyesi;
        transform.position = sabitPoz;

        // Yatay mesafe hesapla
        Vector3 fark = player.position - transform.position;
        fark.y = 0;
        float mesafe = fark.magnitude;

        if (mesafe <= algiMesafesi)
        {
            Vector3 yon = fark.normalized;

            // Hareket et
            Vector3 yeniPoz = transform.position + yon * takipHizi * Time.deltaTime;
            yeniPoz.y = suSeviyesi;
            transform.position = yeniPoz;

            // Yumusak donus
            if (yon != Vector3.zero)
            {
                Quaternion hedefBakis = Quaternion.LookRotation(yon);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, hedefBakis, donusHizi * Time.deltaTime);
            }

            // Saldiri
            if (mesafe <= saldiriMesafesi &&
                Time.time - sonSaldiriZamani > saldiriBekleme)
            {
                Saldir(yon);
            }
        }
    }

    void Saldir(Vector3 saldiriYonu)
    {
        sonSaldiriZamani = Time.time;
        playerMovement.currentStamina -= saldiriHasari;
        playerRb.linearVelocity = saldiriYonu * geriFirlatmaGucu;
        Debug.Log("CANAVAR SALDIRDI! Can: " + playerMovement.currentStamina);
    }
}