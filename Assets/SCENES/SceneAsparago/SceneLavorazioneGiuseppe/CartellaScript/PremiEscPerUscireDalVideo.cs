using UnityEngine;

public class PremiESCperUscireDalVideo : MonoBehaviour
{
    [Header("inserisci il primo elemento da disattivare")]
    [SerializeField] private GameObject primoElemento;

    [Header("inserisci il secondo elemento da disattivare")]
    [SerializeField] private GameObject secondoElemento;

    [Header("inserisci il terzo elemento da disattivare")]
    [SerializeField] private GameObject terzoElemento;

    [Header("inserisci il quarto elemento da attivare")]
    [SerializeField] private GameObject quartoElemento;

    void Update()
    {
        // Se il tasto Escape viene premuto, disattiva/attiva gli elementi specificati
        if (Input.GetKeyDown(KeyCode.Return))
        {
            primoElemento.SetActive(false);
            secondoElemento.SetActive(false);
            terzoElemento.SetActive(false);
            quartoElemento.SetActive(true);
        }
    }
}
