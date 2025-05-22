using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MostraPercentualeLuminosità : MonoBehaviour
{
    [Header("Inserisci il testo che deve variare")]
    [SerializeField] private TMP_Text TestoPercentualeLuminosità; // Testo che deve variare

    [Header("Inserisci lo slider che deve far variare il testo")]
    [SerializeField] private Slider SliderLuminosità; // Slider che deve far variare il testo

    [Header("inserisci la fonte di luce")]
    [SerializeField] private Light Luce; // Fonte di luce che deve variare in base al valore dello slider

    public void CambiaValoreTesto()
    {
        float volume = (SliderLuminosità.value) / 2; // Ottieni il valore dello slider

        TestoPercentualeLuminosità.text = volume.ToString("0") + "%"; // Cambia il testo in base al valore dello slider

    }

    public void ApplicaLuminosità()
    {
        Luce.intensity = SliderLuminosità.value / 100; // Cambia l'intensità della luce in gioco in base al valore dello slider
    }
}
