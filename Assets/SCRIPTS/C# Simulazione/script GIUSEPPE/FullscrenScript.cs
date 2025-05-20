using UnityEngine;
using UnityEngine.UI;

public class FullscrenScript : MonoBehaviour
{
    [Header("insierisci il toggle per il fullscreen")]
    [SerializeField] private Toggle ToggleFullscreen; // Toggle per il fullscreen
    public void CambiaFullscreen()   // Cambia il fullscreen in base al toggle
    { 
        if (ToggleFullscreen.isOn == true) {
            Screen.fullScreen = true; // Se il toggle è attivo, attiva il fullscreen
        }
        else
        {
            Screen.fullScreen = false; // Se il toggle non è attivo, disattiva il fullscreen
        }

    }
}
