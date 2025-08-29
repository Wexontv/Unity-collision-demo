using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zasobnik2 : MonoBehaviour
{
    [SerializeField]
    private GameObject teleport2;

    private void Awake()
    {
        teleport2.SetActive(false);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gracz"))
        {
            teleport2.SetActive(true);
            Debug.Log("Zebrano zasobnik");

            Destroy(gameObject);
        }
    }

    public void aktywujZasobnik()
    {
        gameObject.SetActive(true);
        Debug.Log("Aktywowano zasobnik");
    }
}
