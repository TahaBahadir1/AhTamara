using UnityEngine;
using UnityEngine.SceneManagement;

public class OyunYonetici : MonoBehaviour
{
    [Header("UI Paneller")]
    public GameObject olumPanel;
    public GameObject kazanmaPanel;

    [Header("Zamanlama")]
    public float yenidenBaslamaSuresi = 3f;
    public float sonrakiSahneSuresi = 3f;

    private bool oyunBitti = false;

    public void OlumEkraniGoster()
    {
        if (oyunBitti) return;
        oyunBitti = true;

        if (olumPanel != null)
            olumPanel.SetActive(true);

        // Ayni sahneyi yeniden yukle
        Invoke("SahneyiYenidenYukle", yenidenBaslamaSuresi);
    }

    public void KazanmaEkraniGoster()
    {
        if (oyunBitti) return;
        oyunBitti = true;

        if (kazanmaPanel != null)
            kazanmaPanel.SetActive(true);

        // Sonraki sahneye gec
        Invoke("SonrakiSahneYukle", sonrakiSahneSuresi);
    }

    void SahneyiYenidenYukle()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void SonrakiSahneYukle()
    {
        int siradakiSahne = SceneManager.GetActiveScene().buildIndex + 1;

        // Son bolumse (Bolum3) baska sahne yok
        if (siradakiSahne >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("OYUN BITTI! TEBRIKLER!");
            // Son bolumde tekrar baslat veya ana menuye don
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(siradakiSahne);
        }
    }
}
