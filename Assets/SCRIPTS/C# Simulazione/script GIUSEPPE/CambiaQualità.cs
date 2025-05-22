using UnityEngine;
using TMPro;


public class CambiaQualità : MonoBehaviour
{
    [Header("inserisci il menù dropdown per cambiare la qualità")]
    [SerializeField] private TMP_Dropdown DropdownQualità; // Dropdown per le qualità grafiche

    private void Start() // Inizializza il dropdown delle qualità grafiche
    {
        DropdownQualità.ClearOptions(); // Pulisci le opzioni esistenti dal dropdown
        string[] opzioniQualità = QualitySettings.names; // Ottieni tutte le qualità disponibili

        Debug.Log("Opzioni qualità: " + string.Join(", ", opzioniQualità)); // Stampa le opzioni disponibili nel log

        //DropdownQualità.AddOptions(opzioniQualità); // Aggiungi le opzioni al dropdown
        DropdownQualità.value = QualitySettings.GetQualityLevel(); // Imposta il valore corrente del dropdown
        DropdownQualità.RefreshShownValue(); // Aggiorna il dropdown per mostrare il valore corrente

    }
}
