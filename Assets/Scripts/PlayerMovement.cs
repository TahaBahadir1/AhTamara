using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Karakterimizin hareket hýzý
    public float speed = 5.0f;

    void Update()
    {
        // Klavyeden W, A, S, D veya Yön Tuþlarýna basýlýp basýlmadýðýný okuyoruz.
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Yeni bir 3 boyutlu yön vektörü oluþturuyoruz (Y eksenini 0 yaptýk çünkü uçmuyoruz)
        Vector3 move = new Vector3(x, 0, z);

        // Karakteri oluþturduðumuz yöne doðru, belirlediðimiz hýzda hareket ettiriyoruz
        transform.Translate(move * speed * Time.deltaTime);
    }
}