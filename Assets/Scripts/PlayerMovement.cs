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
    public float drainRate = 10f;
    public float regenRate = 15f;
    [Header("Iþýk ve Mesafe Ayarlarý")]
    public Light fenerLight;
    private float safeAngleLimit;
    [Header("Kara-Deniz Sýnýrý")]
    public float karaSiniri = 30f; // Bu deðeri Inspector'dan ayarlayabilirsin!
    private bool isDead = false;
    [Header("Animasyon Sistemi")]
    private Animator anim;
    void Start()
    {
        currentStamina = maxStamina;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = currentStamina;
        anim = GetComponentInChildren<Animator>();
    }
    void Update()
    {
        if (isDead) return;
        safeAngleLimit = fenerLight.spotAngle / 2.0f;
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(x, 0, z);
        if (move.magnitude > 0.1f)
        {
            Quaternion hedefRotasyon = Quaternion.LookRotation(move);
            float donusHizi = anim.GetBool("KaradaMi") ? 8f : 3f;
            transform.rotation = Quaternion.Slerp(transform.rotation, hedefRotasyon, donusHizi * Time.deltaTime);
        }
        // --- ANÝMASYON: Karaya çýktý mý? ---
        if (anim != null)
        {
            bool karada = transform.position.z >= karaSiniri;
            anim.SetBool("KaradaMi", karada);
            // Karaya çýkýnca Y pozisyonunu düzelt (gömülmeyi önle)
            if (karada)
            {
                Vector3 pos = transform.position;
                pos.y = 8f;
                transform.position = pos;
            }
        }
        // --- STAMÝNA SÝSTEMÝ ---
        Vector3 directionToPlayer = transform.position - fenerLight.transform.position;
        float distanceToPlayer = directionToPlayer.magnitude;
        float angleToPlayer = Vector3.Angle(fenerLight.transform.forward, directionToPlayer);
        bool isInsideRange = distanceToPlayer <= fenerLight.range;
        bool isInsideAngle = angleToPlayer <= safeAngleLimit;
        if (isInsideRange && isInsideAngle)
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += regenRate * Time.deltaTime;
            }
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
            Debug.Log("Karanlýk sular seni yuttu... ÖLDÜN!");
        }
    }
}