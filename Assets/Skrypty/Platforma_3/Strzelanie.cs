using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Strzelanie : MonoBehaviour
{
    [SerializeField]
    private float zasieg = 50f;
    [SerializeField]
    private LayerMask warstwaPrzeciwnikow;

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Strzal();
        }
    }

    private void Strzal()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit, zasieg, warstwaPrzeciwnikow))
        {
            Przeciwnik przeciwnik = hit.collider.GetComponent<Przeciwnik>();

            if(przeciwnik != null )
            {
                przeciwnik.Trafienie();
            }
        }
    }
}
