using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zasobnik4 : MonoBehaviour
{
    [SerializeField]
    private GameObject teleport4;

    private int liczbaWejsc = 0;
    private Renderer zasobnikRendered;

    private void Start()
    {
        teleport4.SetActive(false);
        zasobnikRendered = GetComponent<Renderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gracz"))
        {
            liczbaWejsc++;

            if(liczbaWejsc == 1)
            {
                zasobnikRendered.material.color = Color.green;
            }
            else if(liczbaWejsc > 1)
            {
                teleport4.SetActive(true);
                Debug.Log("Zebrano zasobnik");

                Destroy(gameObject);
            }
        }
    }
}
