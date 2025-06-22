using UnityEngine;

public class PremiEnterPerUscire360 : MonoBehaviour
{

    [Header("Inserisci il primo elemento che deve essere attivato")]
    [SerializeField] private GameObject primoElemento;

    [Header("Inserisci il secondo elemento che deve essere disattivato")]
    [SerializeField] private GameObject secondoElemento;

    [Header("Inserisci il terzo elemento che deve essere disattivato")]
    [SerializeField] private GameObject terzoElemento;

    [Header("Inserisci il quarto elemento che deve essere attivato")]
    [SerializeField] private GameObject quartoElemento;

    [Header("Inserisci il quinto elemento che deve essere disattivato")]
    [SerializeField] private GameObject quintoElemento;



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            // attiva il primo elemento
            primoElemento.SetActive(true);
            // Disattiva il secondo elemento
            secondoElemento.SetActive(false);
            // Disattiva il terzo elemento
            terzoElemento.SetActive(false);
            // Attiva il quarto elemento
            quartoElemento.SetActive(true);
            // Disattiva il quinto elemento
            quintoElemento.SetActive(false);


            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

        }


    }
}
