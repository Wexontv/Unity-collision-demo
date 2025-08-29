using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport2 : MonoBehaviour
{
    private Vector3 teleport2 = new Vector3(100, 0, 0);

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gracz"))
        {
            Teleportacja(other.gameObject, teleport2);
        }
    }

    private void Teleportacja(GameObject gracz, Vector3 nowaPozycja)
    {
        gracz.transform.position = nowaPozycja;
    }
}
