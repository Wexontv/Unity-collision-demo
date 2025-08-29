using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport3 : MonoBehaviour
{
    private Vector3 teleport3 = new Vector3(170, 0, 0);

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gracz"))
        {
            Teleportacja(other.gameObject, teleport3);
        }
    }

    private void Teleportacja(GameObject gracz, Vector3 nowaPozycja)
    {
        gracz.transform.position = nowaPozycja;
    }

}
