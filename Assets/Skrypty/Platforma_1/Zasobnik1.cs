using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zasobnik1 : MonoBehaviour
{
    [SerializeField]
    private GameObject teleport1;

    private void Awake()
    {
        teleport1.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Gracz"))
        {
            teleport1.SetActive(true);
            Debug.Log("Zebrano zasobnik");

            Destroy(gameObject);
        }
    }
}
