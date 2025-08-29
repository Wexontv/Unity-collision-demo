using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KontrolerPrzeciwnikow : MonoBehaviour
{
    [SerializeField]
    private GameObject[] przeciwnicy;
    [SerializeField]
    private GameObject zasobnik;

    private void Update()
    {
        sprawdzPrzeciwnikow();
    }

    public void sprawdzPrzeciwnikow()
    {
        bool czyWszyscyMartwi = true;

        foreach (GameObject przeciwnik in przeciwnicy)
        {
            if(przeciwnik != null)
            {
                czyWszyscyMartwi = false;
                break;
            }
        }

        if (czyWszyscyMartwi && zasobnik != null)
        {
            zasobnik.SetActive(true);
        }
    }
}
