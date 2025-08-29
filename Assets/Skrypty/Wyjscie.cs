using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wyjscie : MonoBehaviour
{
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Zakoñczono gre");
            Application.Quit();
        }
    }
}
