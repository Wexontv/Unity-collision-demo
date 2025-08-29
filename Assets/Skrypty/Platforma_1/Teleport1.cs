using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport1 : MonoBehaviour
{
    private Vector3 teleport1 = new Vector3(50, 1, 0);

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Gracz"))
        {
            Teleportacja(other.gameObject, teleport1);
        }
    }

    private void Teleportacja(GameObject gracz, Vector3 nowaPozycja)
    {
        gracz.transform.position = nowaPozycja;
    }
}
