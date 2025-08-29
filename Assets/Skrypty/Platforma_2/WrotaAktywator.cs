using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WrotaAktywator : MonoBehaviour
{
    [SerializeField]
    private GameObject nastepneWrota;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Gracz"))
        {
            nastepneWrota.SetActive(true);
        }
    }
}
