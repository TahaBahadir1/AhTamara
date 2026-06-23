using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarlari")]
    public float speed = 5.0f;

    [Header("Mobil Kontroller")]
    public Joystick moveJoystick;

    [Header("Stamina Sistemi")]
    public Slider staminaSlider;
    public float maxStamina = 100f;
    public float currentStamina;
    public float drainRate = 10f;
    public float regenRate = 2f;

    [Header("Isik ve Mesafe Ayarlari")]
    public Light fenerLight;
    private float safeAngleLimit;

    [Header("Kara-Deniz Siniri")]
    public float karaSiniri = 30f;

    [Header("Ses Efektleri")]
    public AudioClip hasarSesi;       // Damage Grunt
    public AudioClip yuzmeSesi;       // Water Splash
    private AudioSource audioSource;
    private AudioSource yuzmeAudioSource;
    private bool yuzuyor = false;

    private bool isDead = false;
    private Animator anim;
    private Transform karakterModeli;
    private Rigidbody rb;
    private bool kayaCarpti = false;
    private float carpmaZamani = 0f;

    [Header("Oyun Yonetici")]
    public OyunYonetici oyunYonetici;
    private bool kazandi = false;
    private float karadaZaman = 0f;

    void Start()
    {
        currentStamina = maxStamina;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = currentStamina;
        anim = GetComponentInChildren<Animator>();
        karakterModeli = transform.GetChild(0);
        rb = GetComponent<Rigidbody>();

        // Hasar sesi icin AudioSource
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        // Yuzme sesi icin ayri AudioSource (loop)
        yuzmeAudioSource = gameObject.AddComponent<AudioSource>();
        yuzmeAudioSource.playOnAwake = false;
        yuzmeAudioSource.loop = true;
        yuzmeAudioSource.volume = 0.4f;
        if (yuzmeSesi != null)
            yuzmeAudioSource.clip = yuzmeSesi;
    }

    void FixedUpdate()
    {
        if (isDead) return;

        if (kayaCarpti)
        {
            if (Time.time - carpmaZamani > 0.7f)
                kayaCarpti = false;
            return;
        }

        float x = moveJoystick.Horizontal;
        float z = moveJoystick.Vertical;
        rb.linearVelocity = new Vector3(x * speed, rb.linearVelocity.y, z * speed);
    }

    void Update()
    {
        if (isDead) return;
        safeAngleLimit = fenerLight.spotAngle / 2.0f;

        bool karada = transform.position.z >= karaSiniri;

        float x = moveJoystick.Horizontal;
        float z = moveJoystick.Vertical;
        Vector3 move = new Vector3(x, 0, z);

        // Yuzme sesi kontrolu
        bool hareketVar = move.magnitude > 0.1f && !karada;
        if (hareketVar && !yuzuyor)
        {
            yuzuyor = true;
            if (yuzmeSesi != null && !yuzmeAudioSource.isPlaying)
                yuzmeAudioSource.Play();
        }
        else if (!hareketVar && yuzuyor)
        {
            yuzuyor = false;
            yuzmeAudioSource.Stop();
        }

        // Donus sistemi
        if (move.magnitude > 0.1f)
        {
            float hedefAci = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            Quaternion hedefRotasyon = Quaternion.Euler(0f, hedefAci, 0f);
            karakterModeli.localRotation = Quaternion.RotateTowards(
                karakterModeli.localRotation, hedefRotasyon, 200f * Time.deltaTime);
        }

        if (anim != null)
        {
            anim.SetBool("KaradaMi", karada);
            if (karada)
            {
                Vector3 pos = transform.position;
                pos.y = 8f;
                transform.position = pos;

                // Karada 2 saniye yuruyunce kazan
                if (!kazandi)
                {
                    karadaZaman += Time.deltaTime;
                    if (karadaZaman >= 2f)
                    {
                        kazandi = true;
                        isDead = true; // Hareketi durdur
                        oyunYonetici.KazanmaEkraniGoster();
                    }
                }
            }
        }

        // Stamina
        Vector3 directionToPlayer = transform.position - fenerLight.transform.position;
        float distanceToPlayer = directionToPlayer.magnitude;
        float angleToPlayer = Vector3.Angle(fenerLight.transform.forward, directionToPlayer);

        bool isInsideRange = distanceToPlayer <= fenerLight.range;
        bool isInsideAngle = angleToPlayer <= safeAngleLimit;

        if (isInsideRange && isInsideAngle)
        {
            if (currentStamina < maxStamina)
                currentStamina += regenRate * Time.deltaTime;
        }
        else
        {
            currentStamina -= drainRate * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        staminaSlider.value = currentStamina;

        if (currentStamina <= 0)
        {
            isDead = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            yuzmeAudioSource.Stop();
            oyunYonetici.OlumEkraniGoster();
        }
    }

    // Hasar sesi calan yardimci metod
    public void HasarSesiCal()
    {
        if (hasarSesi != null)
            audioSource.PlayOneShot(hasarSesi);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Kaya"))
        {
            currentStamina -= 25f;
            kayaCarpti = true;
            carpmaZamani = Time.time;
            Vector3 geri = (transform.position - collision.transform.position).normalized;
            rb.linearVelocity = geri * 10f;
            HasarSesiCal();
            Debug.Log("KAYAYA CARPTIN! Can: " + currentStamina);
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Kaya"))
        {
            kayaCarpti = true;
            carpmaZamani = Time.time;
            Vector3 geri = (transform.position - collision.transform.position).normalized;
            rb.linearVelocity = geri * 10f;
        }
    }
}