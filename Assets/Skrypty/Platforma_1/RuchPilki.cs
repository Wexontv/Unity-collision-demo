using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RuchPilki : MonoBehaviour
{
    [SerializeField]
    private float szybkosc = 10f; 
    private Vector3 kierunek = Vector3.left; 

    void Start()
    {
        kierunek = Vector3.back;
    }

    void Update()
    {
        transform.Translate(kierunek * szybkosc * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mur"))
        {
            int losowyKierunek = Random.Range(0, 3);

            if (losowyKierunek == 0)
            {
                kierunek = -kierunek;
            }
            else if (losowyKierunek == 1)
            {
                kierunek = Quaternion.Euler(0, 45, 0) * -kierunek;
            }
            else if (losowyKierunek == 2)
            {
                kierunek = Quaternion.Euler(0, -45, 0) * -kierunek;
            }
        }
        else if (collision.gameObject.CompareTag("Gracz"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            Debug.Log("Kolizja z graczem");
        }
    }
}
