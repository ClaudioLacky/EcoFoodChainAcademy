using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class MostraPercentualeVolume : MonoBehaviour
{
    [Header("Inserisci il testo che deve variare")]
    [SerializeField] private TMP_Text TestoPercentualeVolume; // Testo che deve variare

    [Header("Inserisci lo slider che deve far variare il testo")]
    [SerializeField] private Slider SliderVolume; // Slider che deve far variare il testo

    public void CambiaValoreTesto() {

        TestoPercentualeVolume.text = SliderVolume.value.ToString("0") + "%"; // Cambia il testo in base al valore dello slider

    }

    public void ApplicaVolume() { 

        AudioListener.volume = SliderVolume.value / 100; // Cambia il volume in gioco in base al valore dello slider
    }

}
