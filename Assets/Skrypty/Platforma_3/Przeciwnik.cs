using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Przeciwnik : MonoBehaviour
{
    [SerializeField]
    private int maxLiczbaTrafien = 3;
    private int obecnaLiczbaTrafien = 0;

    private KontrolerPrzeciwnikow kontrolerPrzeciwnikow;

    private void Start()
    {
        kontrolerPrzeciwnikow = FindObjectOfType<KontrolerPrzeciwnikow>();
    }

    public void Trafienie()
    {
        obecnaLiczbaTrafien++;

        Debug.Log("Trafiono przeciwnika, liczba trafieñ: " + obecnaLiczbaTrafien);

        if(obecnaLiczbaTrafien >= maxLiczbaTrafien)
        {
            Destroy(gameObject);
        }
    }
}
