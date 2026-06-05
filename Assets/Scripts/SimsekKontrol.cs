using System.Collections;
using UnityEngine;

public class SimsekKontrol : MonoBehaviour
{
    [Header("Görsel Referanslar")]
    public ParticleSystem simsekParcacigi;
    public Light firtinaIsigi;

    [Header("Ses Referansý")]
    public AudioSource gokGurultusuSesi;   // YENÝ: Ses donanýmýmýz

    [Header("Zaman Ayarlarý")]
    public float minBekleme = 1f;
    public float maxBekleme = 4f;

    [Header("Flaþ Ayarlarý")]
    public float flasSuresi = 0.1f;
    public float flasSiddeti = 5f;

    private float normalIsikSiddeti = 0f;

    void Start()
    {
        StartCoroutine(SimsekDongusu());
    }

    IEnumerator SimsekDongusu()
    {
        while (true)
        {
            float rastgeleSure = Random.Range(minBekleme, maxBekleme);
            yield return new WaitForSeconds(rastgeleSure);
            Tetikle();
        }
    }

    void Tetikle()
    {
        // 1. Görseli oynat
        if (simsekParcacigi != null)
        {
            simsekParcacigi.Play();
        }

        // 2. YENÝ: Sesi patlat!
        if (gokGurultusuSesi != null)
        {
            gokGurultusuSesi.Play();
        }

        // 3. Iþýðý (Flaþ) çaktýr
        StartCoroutine(FlasPatlat());
    }

    IEnumerator FlasPatlat()
    {
        if (firtinaIsigi != null)
        {
            firtinaIsigi.intensity = flasSiddeti;
            yield return new WaitForSeconds(flasSuresi);
            firtinaIsigi.intensity = normalIsikSiddeti;
        }
    }
}