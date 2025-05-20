using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System;

public class CambiaRisoluzione : MonoBehaviour
{
    [Header("Inserisci il ResolutionDropdown")]
    public TMP_Dropdown DropdownRisoluzione; // Dropdown per le risoluzioni
    private Resolution[] risoluzioni; // Array di risoluzioni disponibili

    private void Start() // Inizializza il dropdown delle risoluzioni
    {
        risoluzioni = Screen.resolutions; // Ottieni tutte le risoluzioni disponibili
        DropdownRisoluzione.ClearOptions(); // Pulisci le opzioni esistenti dal dropdown

        List<string> OpzioneRisoluzione = new List<string>(); // Lista in cuio vengono inserite tutte le risoluzioni
        int currentResolutionIndex = 0; // Indice della risoluzione corrente

        for (int i = 0; i < risoluzioni.Length; i++) // Cicla attraverso le risoluzioni disponibili
        {
            string opzione = risoluzioni[i].width + " x " + risoluzioni[i].height + "  " + risoluzioni[i].refreshRateRatio.value.ToString("0") + "Hz";// Crea la stringa per la risoluzione
            OpzioneRisoluzione.Add(opzione); // Aggiungi l'opzione alla lista
            if (risoluzioni[i].width == Screen.width && risoluzioni[i].height == Screen.height) // Controlla se è la risoluzione corrente é uguale a quella dello schermo
            {
                currentResolutionIndex = i; // Trova l'indice della risoluzione corrente
            }
        }

        DropdownRisoluzione.AddOptions(OpzioneRisoluzione); // Aggiungi le opzioni al dropdown
        DropdownRisoluzione.value = currentResolutionIndex; // Imposta il valore corrente del dropdown
        DropdownRisoluzione.RefreshShownValue(); // Aggiorna il dropdown per mostrare il valore corrente
    }

    public void SetResolution() // Metodo per cambiare la risoluzione
    {
        // Cambia la risoluzione in base all'indice selezionato
        Resolution risoluzione = risoluzioni[DropdownRisoluzione.value];
        Screen.SetResolution(risoluzione.width, risoluzione.height,FullScreenMode.FullScreenWindow,risoluzione.refreshRateRatio); // Imposta la risoluzione
    }
}


