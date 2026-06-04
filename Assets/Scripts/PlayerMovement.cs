using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarlari")]
    public float speed = 5.0f;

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

    private bool isDead = false;
    private Animator anim;
    private Transform karakterModeli;
    private Rigidbody rb;
    private bool kayaCarpti = false;
    private float carpmaZamani = 0f;

    void Start()
    {
        currentStamina = maxStamina;
        staminaSlider.maxValue = maxStamina;
        staminaSlider.value = currentStamina;
        anim = GetComponentInChildren<Animator>();
        karakterModeli = transform.GetChild(0);
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        // Kayaya carptiysa hareket etme
        if (kayaCarpti)
        {
            if (Time.time - carpmaZamani > 0.7f)
                kayaCarpti = false;
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        rb.linearVelocity = new Vector3(x * speed, rb.linearVelocity.y, z * speed);
    }

    void Update()
    {
        if (isDead) return;
        safeAngleLimit = fenerLight.spotAngle / 2.0f;

        bool karada = transform.position.z >= karaSiniri;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(x, 0, z);

        if (karada && move.magnitude > 0.1f)
        {
            Quaternion hedefRotasyon = Quaternion.LookRotation(move);
            karakterModeli.rotation = Quaternion.Slerp(
                karakterModeli.rotation, hedefRotasyon, 8f * Time.deltaTime);
        }

        if (anim != null)
        {
            anim.SetBool("KaradaMi", karada);
            if (karada)
            {
                Vector3 pos = transform.position;
                pos.y = 8f;
                transform.position = pos;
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
            Debug.Log("Karanlik sular seni yuttu... OLDUN!");
        }
    }

    // Kayaya ilk carpisma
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
            Debug.Log("KAYAYA CARPTIN! Can: " + currentStamina);
        }
    }

    // Kaya icindeyken surekli geri it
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