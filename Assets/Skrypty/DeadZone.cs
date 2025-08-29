using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DeadZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Gracz"))
        {
            Destroy(other.gameObject);
            Time.timeScale = 0f;

            Debug.Log("Koniec gry!");
        }
    }
}
