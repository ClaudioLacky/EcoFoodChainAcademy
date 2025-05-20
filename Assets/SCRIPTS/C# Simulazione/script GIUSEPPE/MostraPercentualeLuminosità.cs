using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MostraPercentualeLuminosità : MonoBehaviour
{
    [Header("Inserisci il testo che deve variare")]
    [SerializeField] private TMP_Text TestoPercentualeLuminosità; // Testo che deve variare

    [Header("Inserisci lo slider che deve far variare il testo")]
    [SerializeField] private Slider SliderLuminosità; // Slider che deve far variare il testo

    public void CambiaValoreTesto()
    {

        TestoPercentualeLuminosità.text = SliderLuminosità.value.ToString("0") + "%"; // Cambia il testo in base al valore dello slider

    }

    public void ApplicaLuminosità()
    {

    }
}
