using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    public float speed = 5.0f;

    [Header("Stamina (Dayanýklýlýk) Sistemi")]
    public Slider staminaSlider;
    public float maxStamina = 100f;
    public float currentStamina;
    public float drainRate = 10f; // Karanlýkta daha hýzlý eriyelim, gerilim artsýn!
    public float regenRate = 15f; // Iþýkta daha hýzlý dolalým

    [Header("Iþýk ve Mesafe Ayarlarý (YENÝ SÝSTEM)")]
    public Light fenerLight; // Artýk Kule'nin Transform'unu deðil, IÞIK objesinin kendisini istiyoruz!
    private float safeAngleLimit; // Fenerin koruduðu gerçek açýyý kodla otomatik çekeceðiz

    private bool isDead = false;

    void Start()
    {
        currentStamina = maxStamina;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = currentStamina;

        // Fenerin açýsýný otomatik olarak alýyoruz (Örneðin fener 80 derece ise, biz yarýsýný kullanmalýyýz -> 40 derece)
        // Çünkü angle deðeri koninin toplam geniþliðidir, biz merkezden sapmayý ölçeceðiz.
        
    }

    void Update()
    {
        if (isDead) return;
        safeAngleLimit = fenerLight.spotAngle / 2.0f;

        // 1. Karakteri Hareket Ettirme (AYNI KALDI)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(x, 0, z);
        transform.Translate(move * speed * Time.deltaTime);

        // --- 2. YENÝ: AÇI VE MESAFE HESAPLAMA MANTIÐI ---

        // Fenerden karakterimize doðru uzanan görünmez çizgiyi (Vektör'ü) hesapla
        Vector3 directionToPlayer = transform.position - fenerLight.transform.position;
        // Bu çizginin uzunluðunu (mesafeyi) ölç
        float distanceToPlayer = directionToPlayer.magnitude;

        // Þimdi de açýyý ölçelim!
        // Fenerin baktýðý yön (fener.forward) ile, fenerden oyuncuya giden çizgi (directionToPlayer) arasýndaki açýyý hesaplýyoruz.
        float angleToPlayer = Vector3.Angle(fenerLight.transform.forward, directionToPlayer);

        // --- 3. YENÝ: HAYATTA KALMA KONTROLÜ ---
        // (Artýk iki þartýmýz var!)

        bool isInsideRange = distanceToPlayer <= fenerLight.range; // Iþýðýn menzili içindeyiz
        bool isInsideAngle = angleToPlayer <= safeAngleLimit; // Fenerin açýsý içindeyiz (fener bize bakýyor)

        // EÐER ikisinin de içindeysek, güvendeyiz!
        if (isInsideRange && isInsideAngle)
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += regenRate * Time.deltaTime;
            }
        }
        else // Birinden biri eksikse, karanlýktayýz... Can erir!
        {
            currentStamina -= drainRate * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        staminaSlider.value = currentStamina;

        // 4. Ölüm Kontrolü (AYNI KALDI)
        if (currentStamina <= 0)
        {
            isDead = true;
            Debug.Log("Karanlýk sular seni yuttu... ÖLDÜN!");
        }
    }
}