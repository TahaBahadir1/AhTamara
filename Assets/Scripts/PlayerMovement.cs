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

    [Header("Iþýk ve Mesafe Ayarlarý (YENÝ SÝSTEM)")]
    public Light fenerLight;
    private float safeAngleLimit;

    private bool isDead = false;

    [Header("Animasyon Sistemi")]
    private Animator anim; // Alt objedeki Animator'ý tutacak deðiþken

    void Start()
    {
        currentStamina = maxStamina;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = currentStamina;

        // Kapsülün içindeki (alt objedeki) karakterin Animator'ýný otomatik bulur
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (isDead) return;
        safeAngleLimit = fenerLight.spotAngle / 2.0f;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(x, 0, z);
        transform.Translate(move * speed * Time.deltaTime);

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

    // --- FÝZÝK VE ANÝMASYON GEÇÝÞLERÝ ---

    // Karakter bir þeye çarptýðýnda/bastýðýnda çalýþýr
    // Karakter bir þeye çarptýðýnda çalýþýr
    void OnCollisionEnter(Collision collision)
    {
        // Þart aramaksýzýn çarptýðý HER ÞEYÝN adýný ve etiketini konsola yazdýracak:
        Debug.Log("FÝZÝKSEL TEMAS! Çarptýðým Obje: " + collision.gameObject.name + " --- Etiketi: " + collision.gameObject.tag);

        // Eðer bastýðýmýz þeyin etiketi "Kara" ise
        if (collision.gameObject.CompareTag("Kara"))
        {
            Debug.Log("KARA ETÝKETÝNE DEÐDÝM! Animasyon deðiþmeli.");
            if (anim != null)
            {
                anim.SetBool("KaradaMi", true);
            }
        }
    }

    // Karakter bir þeyden ayrýldýðýnda çalýþýr
    void OnCollisionExit(Collision collision)
    {
        // Karadan ayaðýmýzý kesersek (tekrar suya düþersek)
        if (collision.gameObject.CompareTag("Kara"))
        {
           
            if (anim != null)
            {
                anim.SetBool("KaradaMi", false); // Yüzmeye dön
               
            }
          
        }
    }
}