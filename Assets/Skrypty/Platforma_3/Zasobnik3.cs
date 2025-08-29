using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zasobnik3 : MonoBehaviour
{
    [SerializeField]
    private GameObject teleport3;

    private void Awake()
    {
        teleport3.SetActive(false);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gracz"))
        {
            teleport3.SetActive(true);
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
