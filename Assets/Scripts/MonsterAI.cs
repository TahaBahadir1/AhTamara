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

    [Header("Ses Efektleri")]
    public AudioClip saldiriSesi;     // Fleshy Anger
    public AudioClip kukremeSesi;     // Growls Roars
    public float kukremeBekleme = 8f; // Kac saniyede bir kukrer
    private AudioSource audioSource;
    private float sonKukremeZamani = 0f;
    private bool ilkKukreme = true;

    private float sonSaldiriZamani = 0f;

    void Start()
    {
        playerMovement = player.GetComponent<PlayerMovement>();
        playerRb = player.GetComponent<Rigidbody>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.7f; // Yakinlastikca ses artar
        audioSource.maxDistance = 50f;
    }

    void Update()
    {
        if (player == null) return;
        if (playerMovement.currentStamina <= 0) return;

        // Y sabit tut
        Vector3 sabitPoz = transform.position;
        sabitPoz.y = suSeviyesi;
        transform.position = sabitPoz;

        // Yatay mesafe hesapla
        Vector3 fark = player.position - transform.position;
        fark.y = 0;
        float mesafe = fark.magnitude;

        if (mesafe <= algiMesafesi)
        {
            // Ilk gorunce kukre!
            if (ilkKukreme)
            {
                ilkKukreme = false;
                KukremeSesiCal();
            }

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

            // Ara ara kukre
            if (Time.time - sonKukremeZamani > kukremeBekleme)
            {
                KukremeSesiCal();
            }

            // Saldiri
            if (mesafe <= saldiriMesafesi &&
                Time.time - sonSaldiriZamani > saldiriBekleme)
            {
                Saldir(yon);
            }
        }
    }

    void KukremeSesiCal()
    {
        sonKukremeZamani = Time.time;
        if (kukremeSesi != null)
            audioSource.PlayOneShot(kukremeSesi);
    }

    void Saldir(Vector3 saldiriYonu)
    {
        sonSaldiriZamani = Time.time;
        playerMovement.currentStamina -= saldiriHasari;
        playerRb.linearVelocity = saldiriYonu * geriFirlatmaGucu;

        // Saldiri sesi (Fleshy Anger)
        if (saldiriSesi != null)
            audioSource.PlayOneShot(saldiriSesi);

        // Oyuncuda hasar sesi
        playerMovement.HasarSesiCal();

        Debug.Log("CANAVAR SALDIRDI! Can: " + playerMovement.currentStamina);
    }
}